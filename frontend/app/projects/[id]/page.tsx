
'use client'
import useSWR from 'swr'
import { useParams } from 'next/navigation'
const f = (u:string)=>fetch(u,{credentials:'include'}).then(r=>r.json())
export default function Project(){
  const {id}=useParams() as {id:string}
  const API=process.env.NEXT_PUBLIC_API_BASE
  const {data:tasks,mutate}=useSWR(API+`/tasks?projectId=${id}`,f)
  async function add(){ const title=prompt('Task title?')||''; if(!title) return; await fetch(API+`/tasks`,{method:'POST',credentials:'include',headers:{'Content-Type':'application/json'},body:JSON.stringify({projectId:id,title})}); mutate() }
  async function toggle(t:any){ await fetch(API+`/tasks/${t.id}`,{method:'PATCH',credentials:'include',headers:{'Content-Type':'application/json'},body:JSON.stringify({done:!t.done})}); mutate() }
  return (
    <main style={{padding:24}}>
      <h2>Project #{id}</h2>
      <button onClick={add}>New Task</button>
      <ul>{tasks?.map((t:any)=>(<li key={t.id}><label><input type='checkbox' checked={t.done} onChange={()=>toggle(t)}/> {t.title}</label></li>))}</ul>
    </main>
  )
}
