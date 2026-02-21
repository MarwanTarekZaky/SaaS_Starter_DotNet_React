
'use client'
import { useState } from 'react'

export default function Login(){
  const [email,setEmail]=useState('');
  const [password,setPassword]=useState('');
  async function onSubmit(e:any){ e.preventDefault();
    const r = await fetch(process.env.NEXT_PUBLIC_API_BASE+"/auth/login",{method:'POST',credentials:'include',headers:{'Content-Type':'application/json'},body:JSON.stringify({email,password})});
    if(r.ok){ window.location.href='/dashboard'; }
  }
  return (
    <main style={{padding:24}}>
      <h2>Login</h2>
      <form onSubmit={onSubmit}>
        <input placeholder='email' value={email} onChange={e=>setEmail(e.target.value)} />
        <input placeholder='password' type='password' value={password} onChange={e=>setPassword(e.target.value)} />
        <button type='submit'>Login</button>
      </form>
    </main>
  )
}
