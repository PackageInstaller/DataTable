using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Lenna.MiniGame;
using UnityEngine;

public class MonsterPointCenter : MonoBehaviour
{
	public const int maxMonsterNum = 60;

	public static int curMonsterNum;

	private static MonsterPointCenter BJNGHCLFJAL;

	public static Dictionary<HBOBNINIPGL, Vector2> pointDic;

	public List<MonsterPointList> monsterInfoList;

	public List<float> creatMonsterTimeList;

	private int BGDHKDJCPDD;

	private List<MonsterPoint> BJGLBLMIGFI;

	private List<AJKNCHEJGEA> LAICPCIOKGO;

	public static MonsterPointCenter IMEHFOJFKKB => BJNGHCLFJAL;

	[CompilerGenerated]
	private void FFCNLJIPJAL(object BPHHALPPCME)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(sbyte)(/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public MonsterPointCenter()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void HBGHGKJEBNF()
	{
		PCIKKIOHMNI();
		curMonsterNum = 0;
		BGDHKDJCPDD = 0;
		IMEHFOJFKKB.LFODNPFGMBD();
	}

	public void PCIKKIOHMNI()
	{
		if (LAICPCIOKGO == null)
		{
			return;
		}
		for (int i = 0; i < LAICPCIOKGO.Count; i++)
		{
			if (LAICPCIOKGO.get_Item(i) != null)
			{
				LAICPCIOKGO.get_Item(i).OFCHJEBIIKP();
			}
		}
		LAICPCIOKGO.Clear();
	}

	public void LFODNPFGMBD()
	{
		if (LAICPCIOKGO == null)
		{
			LAICPCIOKGO = new List<AJKNCHEJGEA>();
		}
		AJKNCHEJGEA aJKNCHEJGEA = null;
		if (creatMonsterTimeList.Count <= 0)
		{
			return;
		}
		aJKNCHEJGEA = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(creatMonsterTimeList.get_Item(BGDHKDJCPDD), (object BPHHALPPCME) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(sbyte)(/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		LAICPCIOKGO.Add(aJKNCHEJGEA);
	}

	public void JHLJCGPCEJP()
	{
		BGDHKDJCPDD = 0;
		LFODNPFGMBD();
	}

	[CompilerGenerated]
	private void EKPAIIAFFKK(object BPHHALPPCME)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(sbyte)(/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void Awake()
	{
		BJNGHCLFJAL = this;
		KCLJDDDFIPD();
		BJGLBLMIGFI = new List<MonsterPoint>();
	}

	public void JJKIACKFHEJ()
	{
		PCIKKIOHMNI();
		for (int i = 0; i < BJGLBLMIGFI.Count; i++)
		{
			BJGLBLMIGFI.get_Item(i).PCIKKIOHMNI();
		}
	}

	public void KCLJDDDFIPD()
	{
		pointDic = new Dictionary<HBOBNINIPGL, Vector2>();
		pointDic.Add(HBOBNINIPGL.point1, new Vector2(-15f, 8.5f));
		pointDic.Add(HBOBNINIPGL.point2, new Vector2(-7.5f, 9.5f));
		pointDic.Add(HBOBNINIPGL.point3, new Vector2(0f, 10.5f));
		pointDic.Add(HBOBNINIPGL.point4, new Vector2(7.5f, 9.5f));
		pointDic.Add(HBOBNINIPGL.point5, new Vector2(15f, 8.5f));
		pointDic.Add(HBOBNINIPGL.point6, new Vector2(15.5f, 6f));
		pointDic.Add(HBOBNINIPGL.point7, new Vector2(16.5f, 0f));
		pointDic.Add(HBOBNINIPGL.point8, new Vector2(15.5f, -6f));
		pointDic.Add(HBOBNINIPGL.point9, new Vector2(15f, -8.5f));
		pointDic.Add(HBOBNINIPGL.point10, new Vector2(7.5f, -9.5f));
		pointDic.Add(HBOBNINIPGL.point11, new Vector2(0f, -10.5f));
		pointDic.Add(HBOBNINIPGL.point12, new Vector2(-7.5f, -9.5f));
		pointDic.Add(HBOBNINIPGL.point13, new Vector2(-15f, -8.5f));
		pointDic.Add(HBOBNINIPGL.point14, new Vector2(-15.5f, -6f));
		pointDic.Add(HBOBNINIPGL.point15, new Vector2(-16.5f, 0f));
		pointDic.Add(HBOBNINIPGL.point16, new Vector2(-15.5f, 6f));
	}

	private void HFEMCGANLOI()
	{
		if (BGDHKDJCPDD >= monsterInfoList.Count)
		{
			return;
		}
		List<MonsterPointInfo> list = monsterInfoList.get_Item(BGDHKDJCPDD).monsterInfoList;
		for (int i = 0; i < list.Count; i++)
		{
			if (BJGLBLMIGFI.Count < list.Count)
			{
				for (int j = 0; j < list.Count - BJGLBLMIGFI.Count; j++)
				{
					MonsterPoint item = Object.Instantiate(Singleton<IAEHKHOJJGL>.Instance.IDHFENCOJHO);
					BJGLBLMIGFI.Add(item);
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			BJGLBLMIGFI.get_Item(k).OLKDHOBIABH(list.get_Item(k));
			BJGLBLMIGFI.get_Item(k).PFCMEJCNCJO(BGDHKDJCPDD, k);
			BJGLBLMIGFI.get_Item(k).gameObject.SetActive(value: true);
		}
		BGDHKDJCPDD++;
		AJKNCHEJGEA aJKNCHEJGEA = null;
		if (BGDHKDJCPDD >= creatMonsterTimeList.Count)
		{
			return;
		}
		aJKNCHEJGEA = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(creatMonsterTimeList.get_Item(BGDHKDJCPDD), (object BPHHALPPCME) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(sbyte)(/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		LAICPCIOKGO.Add(aJKNCHEJGEA);
	}
}
