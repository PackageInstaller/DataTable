using System.Collections.Generic;
using UnityEngine;

public class TweenAction : MonoBehaviour
{
	public interface IJMLEGOPJOH
	{
		void FEFCMDCNIAL(float CJKIMHCCNEJ);
	}

	public float time = 1f;

	private bool NFNIPMDGOJK;

	private float ANKABIPDNEG;

	private HashSet<IJMLEGOPJOH> HHJKDGBHIDB;

	public bool GCKEKIHDCJN => ANKABIPDNEG > 0f;

	public void MABAKADPOBA()
	{
		NFNIPMDGOJK = false;
	}

	private void FEFCMDCNIAL(float CJKIMHCCNEJ)
	{
		if (HHJKDGBHIDB == null)
		{
			return;
		}
		foreach (IJMLEGOPJOH item in HHJKDGBHIDB)
		{
			item.FEFCMDCNIAL(CJKIMHCCNEJ);
		}
	}

	public void BGGMCDIFKNG(IJMLEGOPJOH EKKHGACDHMG)
	{
		if (HHJKDGBHIDB != null && HHJKDGBHIDB.Contains(EKKHGACDHMG))
		{
			HHJKDGBHIDB.Remove(EKKHGACDHMG);
		}
	}

	public void OFCHJEBIIKP(bool CLCKAACNKPB = false)
	{
		ANKABIPDNEG = 0f;
		if (CLCKAACNKPB)
		{
			FEFCMDCNIAL(1f);
			HHJKDGBHIDB?.Clear();
		}
	}

	private void Update()
	{
		if (ANKABIPDNEG > 0f && !NFNIPMDGOJK)
		{
			ANKABIPDNEG -= Time.deltaTime;
			if (ANKABIPDNEG <= 0f)
			{
				FEFCMDCNIAL(1f);
				HHJKDGBHIDB?.Clear();
			}
			else
			{
				float cJKIMHCCNEJ = 1f - ANKABIPDNEG / time;
				FEFCMDCNIAL(cJKIMHCCNEJ);
			}
		}
	}

	public static TweenAction GMBACJEEACH(GameObject IEELGIJIDAL)
	{
		TweenAction tweenAction = IEELGIJIDAL.gameObject.GetComponent<TweenAction>();
		if (tweenAction == null)
		{
			tweenAction = IEELGIJIDAL.gameObject.AddComponent<TweenAction>();
		}
		if (tweenAction.GCKEKIHDCJN)
		{
			tweenAction.OFCHJEBIIKP();
		}
		return tweenAction;
	}

	public void FANBMNGPLKC()
	{
		NFNIPMDGOJK = true;
	}

	public void PADJHECFOCO()
	{
		NFNIPMDGOJK = false;
		ANKABIPDNEG = time;
		FEFCMDCNIAL(0f);
	}

	public void ICHJCPODGEA(IJMLEGOPJOH EKKHGACDHMG)
	{
		if (HHJKDGBHIDB == null)
		{
			HHJKDGBHIDB = new HashSet<IJMLEGOPJOH>();
		}
		if (!HHJKDGBHIDB.Contains(EKKHGACDHMG))
		{
			HHJKDGBHIDB.Add(EKKHGACDHMG);
		}
	}
}
