using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Lenna.MiniGame;
using GF2.Message;
using UnityEngine;

public class MonsterPoint : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class MIHDCIPILGE
	{
		public MonsterPoint _003C_003E4__this;

		public AJKNCHEJGEA initTimer;

		internal void MFMGOHLKMDE(object o)
		{
			_003C_003E4__this.LJLOBGKBOFK();
			initTimer.OFCHJEBIIKP();
			initTimer = null;
		}

		public MIHDCIPILGE()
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

	[CompilerGenerated]
	private sealed class OPJALFOBBGF
	{
		public AJKNCHEJGEA timer;

		public MonsterPoint _003C_003E4__this;

		public OPJALFOBBGF()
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

		internal void MKNPGPHLPPB(object o)
		{
			_003C_003E4__this.LCBIAIAMCKB();
			timer.OFCHJEBIIKP();
			timer = null;
		}
	}

	public int monsterNum;

	private int HPHLKCHOPPC;

	public Vector2 pointPosition;

	public float delayTime = 0.5f;

	public List<HBOBNINIPGL> list;

	public float firstDelayTime = 5f;

	private bool GIHIHKNJOHH;

	private List<AJKNCHEJGEA> CADLNOFEMMN;

	private int JGHOMMNALCB;

	private int BGDHKDJCPDD;

	public void LJLOBGKBOFK()
	{
		for (int i = 0; i < monsterNum; i++)
		{
			OPJALFOBBGF CS_0024_003C_003E8__locals7 = new OPJALFOBBGF();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			CS_0024_003C_003E8__locals7.timer = null;
			CS_0024_003C_003E8__locals7.timer = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(delayTime * (float)i, (object o) =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.LCBIAIAMCKB();
				CS_0024_003C_003E8__locals7.timer.OFCHJEBIIKP();
				CS_0024_003C_003E8__locals7.timer = null;
			});
			CADLNOFEMMN.Add(CS_0024_003C_003E8__locals7.timer);
		}
	}

	public void ENMOHBBCNEO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		BIGALIJNAOP bIGALIJNAOP = (BIGALIJNAOP)IHIJNGMLPPK.PGLIFEADPLM;
		if (HPHLKCHOPPC == bIGALIJNAOP.OLOAKFLCOME && BGDHKDJCPDD == bIGALIJNAOP.JBIHACIIODH && bIGALIJNAOP.JGHOMMNALCB == JGHOMMNALCB)
		{
			LJLOBGKBOFK();
		}
	}

	public bool HBPHEIILNLA(Vector3 HIBJHKBGELE)
	{
		Transform oGIAGNOJHAO = Singleton<IAEHKHOJJGL>.Instance.NKLOIHCAJOG.OGIAGNOJHAO;
		Vector2[] points = Singleton<IAEHKHOJJGL>.Instance.NKLOIHCAJOG.FCENGDMBEMG.points;
		Vector2 vector = new Vector2(oGIAGNOJHAO.localPosition.x, oGIAGNOJHAO.localPosition.y);
		Vector2 vector2 = vector + points[0];
		Vector2 vector3 = vector + points[1];
		Vector2 vector4 = vector + points[2];
		Vector2 vector5 = vector + points[3];
		if (HIBJHKBGELE.x > vector2.x || HIBJHKBGELE.y > vector2.y)
		{
			return false;
		}
		if (HIBJHKBGELE.x < vector3.x || HIBJHKBGELE.y > vector3.y)
		{
			return false;
		}
		if (HIBJHKBGELE.x < vector4.x || HIBJHKBGELE.y < vector4.y)
		{
			return false;
		}
		if (HIBJHKBGELE.x > vector5.x || HIBJHKBGELE.y < vector5.y)
		{
			return false;
		}
		return true;
	}

	private void OnEnable()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(LAMIONDELAC.RefreshMonster, ENMOHBBCNEO);
		Singleton<MessageSystemEx>.Instance.AddListener(LAMIONDELAC.ClearData, HIEEPMPIBJD);
	}

	public void HIEEPMPIBJD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		PCIKKIOHMNI();
	}

	public void PCIKKIOHMNI()
	{
		for (int i = 0; i < CADLNOFEMMN.Count; i++)
		{
			AJKNCHEJGEA aJKNCHEJGEA = CADLNOFEMMN.get_Item(i);
			if (aJKNCHEJGEA != null)
			{
				aJKNCHEJGEA.OFCHJEBIIKP();
				aJKNCHEJGEA = null;
			}
		}
		CADLNOFEMMN.Clear();
	}

	public void PFCMEJCNCJO(int BGDHKDJCPDD, int JFDBEBMJNEE)
	{
		this.BGDHKDJCPDD = BGDHKDJCPDD;
		JGHOMMNALCB = JFDBEBMJNEE;
	}

	public void LCBIAIAMCKB()
	{
		if (SingleTon<PlayerComponents>.IMEHFOJFKKB == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			Vector3 oPADFCOKLIM = GPLNPIGGKDK(i);
			PoolObject poolObject = PoolManager.IMEHFOJFKKB.ENAJMIKHLCG((GMMGCJNJEAI)HPHLKCHOPPC, oPADFCOKLIM, Quaternion.identity);
			if (poolObject != null)
			{
				poolObject.GetComponent<MonsterBase>()?.OGFDDBGOKBF(BGDHKDJCPDD, JGHOMMNALCB);
			}
		}
	}

	public void OLKDHOBIABH(MonsterPointInfo CBJNHMPKKCN)
	{
		MIHDCIPILGE CS_0024_003C_003E8__locals7 = new MIHDCIPILGE();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		monsterNum = CBJNHMPKKCN.monsterNum;
		HPHLKCHOPPC = CBJNHMPKKCN.nowID;
		delayTime = CBJNHMPKKCN.delayTime;
		list = CBJNHMPKKCN.types;
		firstDelayTime = CBJNHMPKKCN.firstDelayTime;
		if (CADLNOFEMMN == null)
		{
			CADLNOFEMMN = new List<AJKNCHEJGEA>();
		}
		CS_0024_003C_003E8__locals7.initTimer = null;
		CS_0024_003C_003E8__locals7.initTimer = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(firstDelayTime, (object o) =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.LJLOBGKBOFK();
			CS_0024_003C_003E8__locals7.initTimer.OFCHJEBIIKP();
			CS_0024_003C_003E8__locals7.initTimer = null;
		});
		CADLNOFEMMN.Add(CS_0024_003C_003E8__locals7.initTimer);
	}

	private void OnDisable()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(LAMIONDELAC.RefreshMonster, ENMOHBBCNEO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LAMIONDELAC.ClearData, HIEEPMPIBJD);
	}

	public Vector3 GPLNPIGGKDK(int LMOJOLOLOCJ)
	{
		Vector3 vector = new Vector3(SingleTon<PlayerComponents>.IMEHFOJFKKB.transform.position.x + MonsterPointCenter.pointDic.get_Item(list.get_Item(LMOJOLOLOCJ)).x + (float)Random.Range(1, 5), SingleTon<PlayerComponents>.IMEHFOJFKKB.transform.position.y + MonsterPointCenter.pointDic.get_Item(list.get_Item(LMOJOLOLOCJ)).y + (float)Random.Range(1, 5), 0f);
		int num = 0;
		while (!HBPHEIILNLA(vector) && num < 16)
		{
			HBOBNINIPGL key = (HBOBNINIPGL)num;
			vector = new Vector3(SingleTon<PlayerComponents>.IMEHFOJFKKB.transform.position.x + MonsterPointCenter.pointDic.get_Item(key).x + (float)Random.Range(1, 5), SingleTon<PlayerComponents>.IMEHFOJFKKB.transform.position.y + MonsterPointCenter.pointDic.get_Item(key).y + (float)Random.Range(1, 5), 0f);
			num++;
		}
		return vector;
	}
}
