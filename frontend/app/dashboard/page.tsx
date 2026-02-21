
'use client'
import useSWR from 'swr'
const f = (u:string)=>fetch(u,{credentials:'include'}).then(r=>r.json())
export default function Dashboard(){
  const API=process.env.NEXT_PUBLIC_API_BASE
  const {data:user}=useSWR(API+"/auth/me",f)
  const {data:projects,mutate}=useSWR(user?API+"/projects/":"",f)
  async function add(){
    const name=prompt('Project name?')||''; if(!name) return;
    await fetch(API+"/projects/",{method:'POST',credentials:'include',headers:{'Content-Type':'application/json'},body:JSON.stringify({name})});
    mutate()
  }
  return (
    <main style={{padding:24}}>
      <h2>Dashboard</h2>
      <p>User: {user?user.email:'...'}</p>
      <button onClick={()=>add()}>New Project</button>
      <ul>{projects?.map((p:any)=>(<li key={p.id}><a href={'/projects/'+p.id}>{p.name}</a></li>))}</ul>
    </main>
  )
}
