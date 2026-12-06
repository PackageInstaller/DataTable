using System.Collections.Generic;
using UnityEngine;

public static class AHMKBGHDOJG
{
	public class JBJBGILMJCI : JJGEHIAKGGE
	{
		private readonly List<OGBHOLJMCLL> IAOLIBBBGAL = new List<OGBHOLJMCLL>();

		public void GNFCOGGNDKE(string IHIJNGMLPPK)
		{
			foreach (OGBHOLJMCLL item in IAOLIBBBGAL)
			{
				item.GNFCOGGNDKE(IHIJNGMLPPK);
			}
		}

		public void HCACLDKOOCC(string IHIJNGMLPPK)
		{
			foreach (OGBHOLJMCLL item in IAOLIBBBGAL)
			{
				item.HCACLDKOOCC(IHIJNGMLPPK);
			}
		}

		public void MJKIJBPOMNM(OGBHOLJMCLL EGGMLHAMKEM)
		{
			IAOLIBBBGAL.Add(EGGMLHAMKEM);
		}
	}

	private class JOCOPJKJLFM : OGBHOLJMCLL
	{
		public void HCACLDKOOCC(string IHIJNGMLPPK)
		{
			Debug.LogError(IHIJNGMLPPK);
		}

		public void GNFCOGGNDKE(string IHIJNGMLPPK)
		{
			Debug.Log(IHIJNGMLPPK);
		}

		public JOCOPJKJLFM()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public interface OGBHOLJMCLL
	{
		void GNFCOGGNDKE(string IHIJNGMLPPK);

		void HCACLDKOOCC(string IHIJNGMLPPK);
	}

	public interface JJGEHIAKGGE
	{
		void GNFCOGGNDKE(string IHIJNGMLPPK);

		void HCACLDKOOCC(string IHIJNGMLPPK);
	}

	private static HashSet<uint> OJFLKINPOHH(JJGEHIAKGGE LJAAAOGLPCP)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (DKOELFLDODN item in LKPKEOCIFAI.CNOEODGIBLL.GetList())
		{
			foreach (uint item2 in item.KHFGLHBFLCD)
			{
				if (!hashSet.Add(item2))
				{
					LJAAAOGLPCP?.HCACLDKOOCC($"多个Main组里存在相同的GroupId! GroupId:{item2}");
				}
			}
		}
		return hashSet;
	}

	public static void KDJPDDIPJLJ()
	{
		JBJBGILMJCI jBJBGILMJCI = new JBJBGILMJCI();
		jBJBGILMJCI.MJKIJBPOMNM(new JOCOPJKJLFM());
		MLILPKMKPFP(jBJBGILMJCI);
		OMHPIKGFDKC(jBJBGILMJCI);
		ABCJADKCNPK(jBJBGILMJCI);
	}

	private static HashSet<uint> HAGBFDIEKDP(JJGEHIAKGGE LJAAAOGLPCP)
	{
		return OJFLKINPOHH(LJAAAOGLPCP);
	}

	private static void MLILPKMKPFP(JJGEHIAKGGE LJAAAOGLPCP)
	{
		List<OBDMFLALOEH> list = LKPKEOCIFAI.HNBLPIIEGGP.GetList();
		if (list == null)
		{
			return;
		}
		HashSet<uint> hashSet = HAGBFDIEKDP(LJAAAOGLPCP);
		foreach (OBDMFLALOEH item in list)
		{
			if (!hashSet.Contains(item.IHCHOJFOAAJ) && !item.ELNMBEAJDIH)
			{
				LJAAAOGLPCP?.HCACLDKOOCC($"[Tutorial - System] [策划Bug] GroupId: {item.IHCHOJFOAAJ}, 没有在Main组里注册!");
			}
		}
	}

	private static void ABCJADKCNPK(JJGEHIAKGGE LJAAAOGLPCP)
	{
	}

	private static void OMHPIKGFDKC(JJGEHIAKGGE LJAAAOGLPCP)
	{
	}
}
