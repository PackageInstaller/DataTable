using System.Collections;
using System.Reflection;
using UnityEngine;

public class PJBHFIBBAGC : OICJBIDKLHB
{
	private class MFNDHNMFJPE : IEnumerator
	{
		private float EPEFBCMFEGI;

		public object CPBCCELOMJJ
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public bool MoveNext()
		{
			EPEFBCMFEGI -= Time.deltaTime;
			return EPEFBCMFEGI > 0f;
		}

		public MFNDHNMFJPE(WaitForSeconds FADELNKGIFA)
		{
			EPEFBCMFEGI = OCDBOOCCKGN(FADELNKGIFA);
		}

		public float OCDBOOCCKGN(WaitForSeconds BJNGHCLFJAL)
		{
			BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.NonPublic;
			return (float)BJNGHCLFJAL.GetType().GetField("m_Seconds", bindingAttr).GetValue(BJNGHCLFJAL);
		}

		public void Reset()
		{
		}
	}

	private class POJGCNEGAEI : IEnumerator
	{
		private AsyncOperation OGNEAFNNPFO;

		public object CPBCCELOMJJ
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public POJGCNEGAEI(AsyncOperation FAMFIJKJMEL)
		{
			OGNEAFNNPFO = FAMFIJKJMEL;
		}

		public bool MoveNext()
		{
			return !OGNEAFNNPFO.isDone;
		}

		public void Reset()
		{
		}
	}

	public PJBHFIBBAGC(IEnumerator AJNFEKLNILK)
		: base(AJNFEKLNILK)
	{
	}

	protected override void FFHGEFAPGDK(IEnumerator ODLGJBEFNKN)
	{
		if (ODLGJBEFNKN.Current is WaitForSeconds)
		{
			KLAPBPDELBA.Push(new MFNDHNMFJPE(ODLGJBEFNKN.Current as WaitForSeconds));
		}
		else if (ODLGJBEFNKN.Current is AsyncOperation)
		{
			KLAPBPDELBA.Push(new POJGCNEGAEI(ODLGJBEFNKN.Current as AsyncOperation));
		}
		else
		{
			base.FFHGEFAPGDK(ODLGJBEFNKN);
		}
	}
}
