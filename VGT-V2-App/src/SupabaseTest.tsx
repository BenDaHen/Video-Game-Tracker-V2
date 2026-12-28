import { useEffect, useState } from 'react'

import { supabase } from '../utils/supabase'

function SupabaseTest() {
  //Type 'never' errors do not affect Supabase, the call still goes through.

  const [instruments, setInstruments] = useState([])

  useEffect(() => {
    getInstruments()
  }, [])

  async function getInstruments() {
    const { data, error } = await supabase.from('instruments').select()

    if (error) {
      console.error(error)
      return
    }

    setInstruments(data)
  }

  return (
    <ul>
      {instruments.map((instrument) => (
        <li key={instrument.id}>{instrument.name}</li>
      ))}
    </ul>
  )
}

export default SupabaseTest