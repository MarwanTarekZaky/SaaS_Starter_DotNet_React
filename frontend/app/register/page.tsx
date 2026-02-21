
'use client'
import { useState } from 'react'
export default function Register(){
  const [email,setEmail]=useState('');
  const [name,setName]=useState('');
  const [password,setPassword]=useState('');
  const [tenantCode,setTenantCode]=useState('');
  async function onSubmit(e:any){ e.preventDefault();
    const r = await fetch(process.env.NEXT_PUBLIC_API_BASE+"/auth/register",{method:'POST',credentials:'include',headers:{'Content-Type':'application/json'},body:JSON.stringify({email,name,password,tenantCode:tenantCode||null})});
    if(r.ok){ window.location.href='/dashboard'; }
  }
  return (
    <main style={{padding:24}}>
      <h2>Register</h2>
      <form onSubmit={onSubmit}>
        <input placeholder='email' value={email} onChange={e=>setEmail(e.target.value)} />
        <input placeholder='name' value={name} onChange={e=>setName(e.target.value)} />
        <input placeholder='password' type='password' value={password} onChange={e=>setPassword(e.target.value)} />
        <input placeholder='tenant code (optional)' value={tenantCode} onChange={e=>setTenantCode(e.target.value)} />
        <button type='submit'>Create</button>
      </form>
    </main>
  )
}
