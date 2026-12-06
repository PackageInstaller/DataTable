using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using XLua.LuaUiBind;

public class HDDIAKLCDEP
{
	[CompilerGenerated]
	private sealed class DGGNGIGOGEB
	{
		public MJDGGFCLNLM npcRole;

		public DGGNGIGOGEB()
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

		internal int CEOGBPPIKDC(HKGPJAKNMDP a, HKGPJAKNMDP b)
		{
			List<uint> list = npcRole.HHKDFLPHHAJ.IHEGMBKHFLJ;
			if (!list.Contains(a.IMMLAELBCLA) && list.Contains(b.IMMLAELBCLA))
			{
				return 1;
			}
			return 0;
		}
	}

	private CMNMBFLLOEL DNCKBKMADAG;

	private List<HKGPJAKNMDP> KPGAMDGOFDE = new List<HKGPJAKNMDP>();

	private List<OBLGJKLAMBI> BPPJLEBFIEG = new List<OBLGJKLAMBI>();

	private Transform PPJGFEAOAKE;

	private GameObject LLJMDMEOLKJ;

	private Transform PEMECPCCEIA;

	private GEDOJPFMCMG GOOLPILJHAE;

	[CompilerGenerated]
	private int ANFNAEHIEDN__BackingField;

	private IMACBEIAMOK OGAHJJLDFAI;

	private bool PJNEOMIAOBP;

	public int MMABMKNFHBL
	{
		[CompilerGenerated]
		get
		{
			return ANFNAEHIEDN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ANFNAEHIEDN__BackingField = value;
		}
	}

	public void NIMMFFKABHD()
	{
		if (BPPJLEBFIEG == null)
		{
			return;
		}
		foreach (OBLGJKLAMBI item in BPPJLEBFIEG)
		{
			item?.DEHGFGAHFOJ(LHAKAMMMCHM: false);
		}
		OGAHJJLDFAI?.BNOBGDLBPPM?.FPNPPHIPMGF(ECACABAAFDJ: false);
	}

	private void OJFPKBCMNAL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		foreach (OBLGJKLAMBI item in BPPJLEBFIEG)
		{
			item?.MKIBMFGPFHB();
		}
	}

	public void JBJPIHECIAB()
	{
		int count = BPPJLEBFIEG.Count;
		_ = MMABMKNFHBL;
		for (int i = 0; i < count; i++)
		{
			OBLGJKLAMBI oBLGJKLAMBI = BPPJLEBFIEG.get_Item(i);
			if (oBLGJKLAMBI.LLJMDMEOLKJ.activeSelf)
			{
				oBLGJKLAMBI.DEHGFGAHFOJ(LHAKAMMMCHM: true);
				OGAHJJLDFAI.BNOBGDLBPPM.DGBFMLNLDBK(oBLGJKLAMBI.PAICNDDONKG);
				OGAHJJLDFAI.BNOBGDLBPPM.FPNPPHIPMGF(ECACABAAFDJ: true);
				break;
			}
		}
	}

	public void ONKHFLMAMGE(bool OIFIACEEPBO)
	{
		int count = BPPJLEBFIEG.Count;
		foreach (OBLGJKLAMBI item in BPPJLEBFIEG)
		{
			item.DEHGFGAHFOJ(LHAKAMMMCHM: false);
		}
		int num = MMABMKNFHBL;
		for (int i = 1; i <= count; i++)
		{
			num = (OIFIACEEPBO ? ((count + num - 1) % count) : ((num + 1) % count));
			OBLGJKLAMBI oBLGJKLAMBI = BPPJLEBFIEG.get_Item(num);
			if (oBLGJKLAMBI.LLJMDMEOLKJ.activeSelf)
			{
				oBLGJKLAMBI.DEHGFGAHFOJ(LHAKAMMMCHM: true);
				MMABMKNFHBL = num;
				OGAHJJLDFAI.BNOBGDLBPPM.DGBFMLNLDBK(oBLGJKLAMBI.PAICNDDONKG);
				break;
			}
		}
	}

	public HDDIAKLCDEP(IMACBEIAMOK DOOKDDOEPED, Transform KMJIHGABOMM)
	{
		OGAHJJLDFAI = DOOKDDOEPED;
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		PPJGFEAOAKE = component.GMBACJEEACH<Transform>("mGrpEmenySkill");
		LLJMDMEOLKJ = PPJGFEAOAKE.gameObject;
		PEMECPCCEIA = component.GMBACJEEACH<Transform>("mEnemyListRoot");
		Singleton<MessageSystemEx>.Instance.AddListener(661u, OJFPKBCMNAL);
	}

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < BPPJLEBFIEG.Count; i++)
		{
			BPPJLEBFIEG.get_Item(i).MHEEICBDOEE();
		}
		KPGAMDGOFDE.Clear();
		BPPJLEBFIEG.Clear();
		KPGAMDGOFDE = null;
		BPPJLEBFIEG = null;
		GOOLPILJHAE = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(661u, OJFPKBCMNAL);
	}

	private OBLGJKLAMBI LBBJDCHILFM(int JFDBEBMJNEE)
	{
		OBLGJKLAMBI oBLGJKLAMBI = null;
		if (BPPJLEBFIEG.Count > JFDBEBMJNEE)
		{
			oBLGJKLAMBI = BPPJLEBFIEG.get_Item(JFDBEBMJNEE);
		}
		else
		{
			oBLGJKLAMBI = new OBLGJKLAMBI(PEMECPCCEIA, JFDBEBMJNEE);
			BPPJLEBFIEG.Add(oBLGJKLAMBI);
		}
		return oBLGJKLAMBI;
	}

	public void IPEDCMCEPAF(GEDOJPFMCMG IOJPEFJHEJM, bool IDJOLHPECMD)
	{
		if (DNCKBKMADAG == null)
		{
			DNCKBKMADAG = new CMNMBFLLOEL(LLJMDMEOLKJ, BNNFHJFCMOF: true);
		}
		if ((IOJPEFJHEJM != null) & IDJOLHPECMD)
		{
			DGGNGIGOGEB CS_0024_003C_003E8__locals4 = new DGGNGIGOGEB();
			KPGAMDGOFDE.Clear();
			KPGAMDGOFDE.AddRange(IOJPEFJHEJM.OCJLCBGAEFH());
			foreach (OBLGJKLAMBI item in BPPJLEBFIEG)
			{
				item.FPNPPHIPMGF(ECACABAAFDJ: false);
			}
			if ((CS_0024_003C_003E8__locals4.npcRole = IOJPEFJHEJM as MJDGGFCLNLM) != null && CS_0024_003C_003E8__locals4.npcRole.HHKDFLPHHAJ != null && CS_0024_003C_003E8__locals4.npcRole.HHKDFLPHHAJ.IHEGMBKHFLJ != null)
			{
				KPGAMDGOFDE.Sort((HKGPJAKNMDP a, HKGPJAKNMDP b) =>
				{
					List<uint> list = CS_0024_003C_003E8__locals4.npcRole.HHKDFLPHHAJ.IHEGMBKHFLJ;
					return (!list.Contains(a.IMMLAELBCLA) && list.Contains(b.IMMLAELBCLA)) ? 1 : 0;
				});
			}
			if (IOJPEFJHEJM is IMIPKEGHHMP || IOJPEFJHEJM is MJDGGFCLNLM || IOJPEFJHEJM is JLHMKBPLDGB || IOJPEFJHEJM is OAPGPFCGHPA)
			{
				KPGAMDGOFDE.Sort((HKGPJAKNMDP a, HKGPJAKNMDP b) =>
				{
					if (a.OHJJNCNJCCN.MIPELPHMBBM && !b.OHJJNCNJCCN.MIPELPHMBBM)
					{
						return 1;
					}
					if (!a.OHJJNCNJCCN.MIPELPHMBBM && b.OHJJNCNJCCN.MIPELPHMBBM)
					{
						return -1;
					}
					int num2 = a.OHJJNCNJCCN.GEGFPOOFMCO.OMFMEJFDJAP - b.OHJJNCNJCCN.GEGFPOOFMCO.OMFMEJFDJAP;
					return (num2 != 0) ? num2 : 0;
				});
			}
			int num = 0;
			foreach (HKGPJAKNMDP item2 in KPGAMDGOFDE)
			{
				if ((IOJPEFJHEJM is JLHMKBPLDGB || IOJPEFJHEJM is OAPGPFCGHPA) && CABDKIHGEDP.NKFPKIKGMLE)
				{
					if (!FKMFKJHEBJL.IKGMDJIAFJO(item2.OHJJNCNJCCN.BJHIGAPDGBP))
					{
						continue;
					}
				}
				else if (!FKMFKJHEBJL.OKHOICOHOCK(IOJPEFJHEJM, item2.OHJJNCNJCCN.BJHIGAPDGBP))
				{
					continue;
				}
				OBLGJKLAMBI oBLGJKLAMBI = LBBJDCHILFM(num);
				oBLGJKLAMBI.MKFILCAHEFO(IOJPEFJHEJM, item2, num, PEMECPCCEIA);
				oBLGJKLAMBI.Update();
				oBLGJKLAMBI.FPNPPHIPMGF(ECACABAAFDJ: true);
				oBLGJKLAMBI.FFPGDKDNKDL();
				num++;
			}
			DNCKBKMADAG.FJCKNDEFDKB(!PJNEOMIAOBP);
			GOOLPILJHAE = IOJPEFJHEJM;
		}
		else
		{
			DNCKBKMADAG.AKPGFBCHOBE();
		}
		PJNEOMIAOBP = IDJOLHPECMD;
	}
}
