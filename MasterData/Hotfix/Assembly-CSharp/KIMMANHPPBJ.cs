using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KIMMANHPPBJ : FCIOAMHJMGM
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KBJCBFMKLBP;

	private Text EJFFECAHOBO;

	private Button MCKMLCMGICI;

	private RectTransform JKOHDPMFACP;

	private RectTransform LDGNJDGPPJD;

	private RectTransform EJGGFKJKHPB;

	private RectTransform JCJNOOPKCPN;

	private Text GKBKEFPNHED;

	private ScrollListChild CNDDCHCLCKB;

	private ScrollListChild GJBJJKHMLDG;

	private KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF FCCAIMEGIKH;

	public KIMMANHPPBJ(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
		: base(IIHMKDNGOAA, NMMILDIJDLE)
	{
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KBJCBFMKLBP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvOld");
		EJFFECAHOBO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvNew");
		MCKMLCMGICI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLevelUp");
		JKOHDPMFACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Arrow");
		LDGNJDGPPJD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LvNew");
		GKBKEFPNHED = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LevelTip");
		EJGGFKJKHPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Max");
		JCJNOOPKCPN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NoMax");
		CNDDCHCLCKB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSrollListChild_Attr");
		GJBJJKHMLDG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSrollListChild_NextAttr");
		FCCAIMEGIKH = NMMILDIJDLE;
	}

	protected override void NIMKNBBCKNB()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (byte)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xC7*/;
		}
	}

	protected override void FLIIGJBBNIH()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (ulong)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xC7*/;
		}
	}

	private void PCKOCMJIDKA()
	{
		if (!FCCAIMEGIKH.PDOHBMDKNGL)
		{
			return;
		}
		FCCAIMEGIKH.DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<ELCLECKEIGP>.Instance.CALHJCNBOLL((int BPHHALPPCME) =>
		{
			if (BPHHALPPCME == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCafeBarLvUpDialog, new MCECKNLKMEK.OGOFOKPKOCP
				{
					FLENMJFHPKK = FCCAIMEGIKH.DLODMMBEMDK
				});
			}
			else
			{
				FCCAIMEGIKH.DLODMMBEMDK(NGADOECMJMP: true);
			}
		});
	}

	public override void OOBMAFNFHCM()
	{
		base.OOBMAFNFHCM();
		uint num = Singleton<ELCLECKEIGP>.Instance.NIHEDHBBFOA;
		bool flag = Singleton<ELCLECKEIGP>.Instance.OHOIJMOCHMP;
		JKOHDPMFACP.KJKHOEOBEPE(!flag);
		LDGNJDGPPJD.KJKHOEOBEPE(!flag);
		CNDDCHCLCKB.PNIJEOPHBEE();
		GJBJJKHMLDG.PNIJEOPHBEE();
		KIKJDCOFFCL dataById = LKPKEOCIFAI.LKIOOPGAHFC.GetDataById(num);
		KBJCBFMKLBP.text = dataById.NMGLCKOGMPM.ToString();
		new FMPMCGNJNPB(CNDDCHCLCKB.JBJILGPFMHJ()).MPHJAACACAG(dataById.HJIEKEMOAPE, dataById.AGIAEBKPEIM.First());
		if (!flag)
		{
			KIKJDCOFFCL dataById2 = LKPKEOCIFAI.LKIOOPGAHFC.GetDataById(num + 1);
			new FMPMCGNJNPB(GJBJJKHMLDG.JBJILGPFMHJ()).MPHJAACACAG(dataById2.HJIEKEMOAPE, dataById2.AGIAEBKPEIM.First());
			EJFFECAHOBO.text = dataById2.NMGLCKOGMPM.ToString();
		}
		MCKMLCMGICI.KJKHOEOBEPE(!flag);
		MCKMLCMGICI.ABKMCKCGHPF(PCKOCMJIDKA);
		uint num2 = Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL;
		Transform aAKDAINNPBB = MCKMLCMGICI.GetComponent<LuaBindingNew>().GMBACJEEACH<Transform>("mTrans_RedPoint");
		if (!flag)
		{
			uint num3 = LKPKEOCIFAI.LKIOOPGAHFC.GetDataById(num + 1).OGCAPAPBEFE;
			aAKDAINNPBB.KJKHOEOBEPE(num2 >= num3);
			GKBKEFPNHED.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800745), num3);
			GKBKEFPNHED.KJKHOEOBEPE(num2 < num3);
			MCKMLCMGICI.interactable = num2 >= num3;
			EJGGFKJKHPB.KJKHOEOBEPE(JLDANEKNAAH: false);
			JCJNOOPKCPN.KJKHOEOBEPE(num2 < num3);
		}
		else
		{
			aAKDAINNPBB.KJKHOEOBEPE(JLDANEKNAAH: false);
			GKBKEFPNHED.KJKHOEOBEPE(JLDANEKNAAH: false);
			MCKMLCMGICI.interactable = false;
			EJGGFKJKHPB.KJKHOEOBEPE(JLDANEKNAAH: true);
			JCJNOOPKCPN.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	[CompilerGenerated]
	private void OIOKDPKJMIA(int BPHHALPPCME)
	{
		if (BPHHALPPCME == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCafeBarLvUpDialog, new MCECKNLKMEK.OGOFOKPKOCP
			{
				FLENMJFHPKK = FCCAIMEGIKH.DLODMMBEMDK
			});
		}
		else
		{
			FCCAIMEGIKH.DLODMMBEMDK(NGADOECMJMP: true);
		}
	}

	public override void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		OOBMAFNFHCM();
	}
}
