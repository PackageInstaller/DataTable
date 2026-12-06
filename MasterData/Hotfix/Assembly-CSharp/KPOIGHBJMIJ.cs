using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using MiniGames.TpsShoot;
using UnityEngine;

public class KPOIGHBJMIJ : MNHKAOEMKKJ, Enemy.PKMHHLPGCCE
{
	public class GOOHHGJEKMG
	{
		public int DFEOLOMNKLF;

		public int JFDBEBMJNEE;

		public Collider KILFPECINGN;

		public GOOHHGJEKMG()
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

	private float DFHBHLEEKLC = -99999f;

	private uint KFHOJGCKPCL;

	private uint FGOCPGNCHNF;

	private uint FMBJOMEJLKA;

	private uint BJIPCCIMJAL;

	private int BKGAOBOOEJK;

	public bool KDIKOAGBKKI;

	public bool IBBANOPDLJE;

	public List<GOOHHGJEKMG> ACDFPHHPPHF = new List<GOOHHGJEKMG>();

	public float DPEAFKPIDAC = 2f;

	private bool MPKBDMAKDDD => FBIKMFPLMAA.AGFOOEIJDHF.lifeTime >= DPEAFKPIDAC;

	public int EGGIKNAFNIG(Character NDAJIJLLPDN, int LOKMLJIFKIO, Collider BNJHBAFAOPD)
	{
		if (!MPKBDMAKDDD)
		{
			return 0;
		}
		if (KDIKOAGBKKI)
		{
			foreach (GOOHHGJEKMG item in ACDFPHHPPHF)
			{
				if (!(item.KILFPECINGN == BNJHBAFAOPD))
				{
					continue;
				}
				item.DFEOLOMNKLF -= LOKMLJIFKIO;
				if (item.DFEOLOMNKLF <= 0)
				{
					ACDFPHHPPHF.Remove(item);
					Animator component = item.KILFPECINGN.transform.Find((item.JFDBEBMJNEE + 1).ToString()).GetChild(0).GetComponent<Animator>();
					if (component != null)
					{
						component.SetInteger("Int", (item.JFDBEBMJNEE == BKGAOBOOEJK) ? 1 : 2);
					}
				}
				break;
			}
			return 0;
		}
		if (FBIKMFPLMAA.MJLJPJGDOHN.HJLFIPMGNGH == OJHAEMCFGCP.Stun)
		{
			return LOKMLJIFKIO;
		}
		return 0;
	}

	public KPOIGHBJMIJ(PCBDHNINODD EPKAPFGDHLC)
		: base(EPKAPFGDHLC)
	{
	}

	public override void HEDCNIKFCDC()
	{
		Vector3 position = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.player.transform.position;
		position.y = PPJGFEAOAKE.position.y;
		AEDFHHMOFEA<EPKDEGLEOIK>().BPDALEJBNMO(position);
		KDIKOAGBKKI = false;
		DFHBHLEEKLC = -99999f;
		RepeatedField<uint> repeatedField = FBIKMFPLMAA.ALAONCHIHOP.PDAMLPIOGEO;
		if (repeatedField.Count < 4)
		{
			LoggerHelper.Error("ai参数不足" + FBIKMFPLMAA.ALAONCHIHOP.IHCHOJFOAAJ);
			return;
		}
		KFHOJGCKPCL = repeatedField[0];
		FGOCPGNCHNF = repeatedField[1];
		FMBJOMEJLKA = repeatedField[2];
		BJIPCCIMJAL = repeatedField[3];
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (!MPKBDMAKDDD)
		{
			return;
		}
		float num = AEDFHHMOFEA<FPFJNNFJKFB>().JOKJKBCBJAG(NANILKEGECB.SkillBan);
		if (FBIKMFPLMAA.MJLJPJGDOHN.HJLFIPMGNGH == OJHAEMCFGCP.Idle && !KDIKOAGBKKI && !IBBANOPDLJE && num <= 0f)
		{
			MGNGELDIAPD mGNGELDIAPD = FBIKMFPLMAA.AEDFHHMOFEA<MGNGELDIAPD>();
			List<MGNGELDIAPD.FDNBMIPBPGF> mFLGKHJPBGN = mGNGELDIAPD.MFLGKHJPBGN;
			BKGAOBOOEJK = UnityEngine.Random.Range(0, mFLGKHJPBGN.Count);
			mGNGELDIAPD.FKAKPNKCKJO(mFLGKHJPBGN.get_Item(BKGAOBOOEJK));
			DFHBHLEEKLC = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
			List<Collider> limitFoibleRoot = FBIKMFPLMAA.AGFOOEIJDHF.bindInfo.limitFoibleRoot;
			foreach (Collider item in limitFoibleRoot)
			{
				item.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			int[] array = Enumerable.Range(0, limitFoibleRoot.Count).OrderBy((Func<int, float>)((int x) =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0x24*/;
			})).Take((int)BJIPCCIMJAL)
				.ToArray();
			ACDFPHHPPHF.Clear();
			int[] array2 = array;
			foreach (int index in array2)
			{
				ACDFPHHPPHF.Add(new GOOHHGJEKMG
				{
					DFEOLOMNKLF = (int)FGOCPGNCHNF,
					JFDBEBMJNEE = -1,
					KILFPECINGN = limitFoibleRoot.get_Item(index)
				});
			}
			KDIKOAGBKKI = true;
			array2 = Enumerable.Range(0, ACDFPHHPPHF.Count).OrderBy((Func<int, float>)((int x) =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0x24*/;
			})).Take((int)FMBJOMEJLKA)
				.ToArray();
			foreach (int index2 in array2)
			{
				ACDFPHHPPHF.get_Item(index2).JFDBEBMJNEE = BKGAOBOOEJK;
			}
			List<int> list = Enumerable.Range(0, 4).ToList();
			list.Remove(BKGAOBOOEJK);
			foreach (GOOHHGJEKMG item2 in ACDFPHHPPHF)
			{
				if (item2.JFDBEBMJNEE == -1)
				{
					item2.JFDBEBMJNEE = list.get_Item(UnityEngine.Random.Range(0, list.Count));
				}
			}
			foreach (GOOHHGJEKMG item3 in ACDFPHHPPHF)
			{
				Transform transform = item3.KILFPECINGN.transform;
				for (int num3 = 1; num3 <= 4; num3++)
				{
					Transform transform2 = transform.Find(num3.ToString());
					transform2.KJKHOEOBEPE(num3 == item3.JFDBEBMJNEE + 1);
					if (num3 == item3.JFDBEBMJNEE + 1)
					{
						Animator component = transform2.GetChild(0).GetComponent<Animator>();
						if (component != null)
						{
							component.keepAnimatorControllerStateOnDisable = true;
							component.SetInteger("Int", 0);
						}
					}
				}
			}
		}
		if (FBIKMFPLMAA.MJLJPJGDOHN.HJLFIPMGNGH == OJHAEMCFGCP.Stun)
		{
			IBBANOPDLJE = false;
		}
		if (KDIKOAGBKKI && FBIKMFPLMAA.MJLJPJGDOHN.HJLFIPMGNGH == OJHAEMCFGCP.Idle)
		{
			foreach (GOOHHGJEKMG item4 in ACDFPHHPPHF)
			{
				item4.KILFPECINGN.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			foreach (Collider item5 in FBIKMFPLMAA.AGFOOEIJDHF.bindInfo.foibleRoot)
			{
				item5.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			foreach (GOOHHGJEKMG item6 in ACDFPHHPPHF)
			{
				if (item6.JFDBEBMJNEE == BKGAOBOOEJK)
				{
					return;
				}
			}
			KDIKOAGBKKI = false;
			IBBANOPDLJE = true;
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.LIMIAENPJNA(FBIKMFPLMAA.AGFOOEIJDHF, KFHOJGCKPCL);
		}
		if (KDIKOAGBKKI)
		{
			return;
		}
		if (ACDFPHHPPHF.Count > 0)
		{
			foreach (GOOHHGJEKMG item7 in ACDFPHHPPHF)
			{
				Animator component2 = item7.KILFPECINGN.transform.Find((item7.JFDBEBMJNEE + 1).ToString()).GetChild(0).GetComponent<Animator>();
				if (component2 != null)
				{
					component2.SetInteger("Int", (item7.JFDBEBMJNEE == BKGAOBOOEJK) ? 1 : 2);
				}
			}
			ACDFPHHPPHF.Clear();
		}
		foreach (Collider item8 in FBIKMFPLMAA.AGFOOEIJDHF.bindInfo.foibleRoot)
		{
			item8.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}
}
