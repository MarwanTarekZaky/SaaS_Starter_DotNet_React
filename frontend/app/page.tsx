
import Link from 'next/link'
export default function Home(){
  return (
    <main style={{padding:24}}>
      <h1>SaaS Starter</h1>
      <p>Welcome. Please <Link href="/login">login</Link> or <Link href="/register">register</Link>.</p>
    </main>
  )
}
