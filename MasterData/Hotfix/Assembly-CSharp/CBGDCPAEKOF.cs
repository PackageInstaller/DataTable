using System;
using System.Collections.Generic;

public class CBGDCPAEKOF : FPPKIEHPIGK
{
	private const int CBPAMHJKAHN = 8;

	private const int ILPIICIBPFG = 1000;

	private const int NABFOAMBDKB = 100;

	private const int LGDMKNCDFNH = 10;

	private Dictionary<AGFLMOJPJHF, int[]> HDBJHBOHDDL = new Dictionary<AGFLMOJPJHF, int[]>
	{
		{
			AGFLMOJPJHF.GunInfo,
			new int[2] { 0, 2 }
		},
		{
			AGFLMOJPJHF.Talents,
			new int[2] { 2, 1 }
		},
		{
			AGFLMOJPJHF.TalentLv,
			new int[2] { 3, 1 }
		},
		{
			AGFLMOJPJHF.Setting,
			new int[2] { 4, 1 }
		},
		{
			AGFLMOJPJHF.PresetList,
			new int[2] { 5, 2 }
		}
	};

	public override byte IAFJDOGNNLM => 1;

	protected override Dictionary<AGFLMOJPJHF, int[]> KEOOHEFDIGC => HDBJHBOHDDL;

	public override List<MLMMPABNOGP> FDDGLFNJIBK(byte[] DMLAAAJAFLL)
	{
		if (AJOLKBDEEKI == 0)
		{
			MLDAFJNLOII(DMLAAAJAFLL);
		}
		if (BONCLPDJIMF == null)
		{
			GHPEODIDHAF(DMLAAAJAFLL);
		}
		if (HBOJFENGGDK == null)
		{
			DIPKFPOAKJL(DMLAAAJAFLL);
		}
		if (AMJGFMFCEPA == null)
		{
			AMJGFMFCEPA = MGBILBPFPJF.OFPIDEFDFDA(AJOLKBDEEKI, CBIHNIOPCKJ, BONCLPDJIMF, HBOJFENGGDK);
		}
		int num = KEOOHEFDIGC.get_Item(AGFLMOJPJHF.PresetList)[0];
		int num2 = (DMLAAAJAFLL.Length - num - 1) / 2;
		List<MLMMPABNOGP> list = new List<MLMMPABNOGP>(num2);
		for (int i = 0; i < num2; i++)
		{
			ushort num3 = BitConverter.ToUInt16(DMLAAAJAFLL, num + i * 2);
			int key = num3 / 1000;
			int kMOEEMLKOPC = num3 % 1000 / 100;
			int oMDMFKJLGDO = num3 % 100 / 10;
			int fJNMJHHEEME = num3 % 10;
			MLMMPABNOGP mLMMPABNOGP = new MLMMPABNOGP();
			if (AMJGFMFCEPA.TryGetValue((uint)key, out var value))
			{
				mLMMPABNOGP.KJGEAFMDCND(value);
				mLMMPABNOGP.AEICKLGAAHM((uint)fJNMJHHEEME);
				uint iHCHOJFOAAJ = MGBILBPFPJF.LIKDJGDGJOL(MGBILBPFPJF.IEIHDHPJCHB(value), (uint)kMOEEMLKOPC, (uint)oMDMFKJLGDO);
				mLMMPABNOGP.DAMFPKKIEJC(iHCHOJFOAAJ);
				list.Add(mLMMPABNOGP);
			}
		}
		return list;
	}

	public override List<uint> GHPEODIDHAF(byte[] DMLAAAJAFLL)
	{
		if (AJOLKBDEEKI == 0)
		{
			MLDAFJNLOII(DMLAAAJAFLL);
		}
		uint[] array = MGBILBPFPJF.GKCNNICEGGN(AJOLKBDEEKI);
		int[] array2 = KEOOHEFDIGC.get_Item(AGFLMOJPJHF.Talents);
		byte b = DMLAAAJAFLL[array2[0]];
		BONCLPDJIMF = new List<uint>(6);
		for (int i = 0; i < 6; i++)
		{
			int num = 1 << 7 - i;
			if ((b & num) == num)
			{
				BONCLPDJIMF.Add(array[i]);
			}
		}
		if (BONCLPDJIMF.Count < 3)
		{
			for (int j = 0; j < 3 - BONCLPDJIMF.Count; j++)
			{
				BONCLPDJIMF.Add(0u);
			}
		}
		for (int k = 6; k < 8; k++)
		{
			int num2 = 1 << 7 - k;
			if ((b & num2) == num2)
			{
				BONCLPDJIMF.Add(array[k]);
			}
		}
		if (BONCLPDJIMF.Count < 6)
		{
			for (int l = 0; l < 6 - BONCLPDJIMF.Count; l++)
			{
				BONCLPDJIMF.Add(0u);
			}
		}
		return BONCLPDJIMF;
	}

	protected override void EGOGAPGDKJL(MLMMPABNOGP NNCOHMGCOJD, ref List<byte> DMLAAAJAFLL)
	{
		if (AJOLKBDEEKI == 0)
		{
			AiPresetShareData.MLMGJKIELBH("未设置GunInfo，将无法正确获取人形技能！");
		}
		if (BONCLPDJIMF == null)
		{
			AiPresetShareData.MLMGJKIELBH("未设置Talents，将无法正确获取人形技能！");
		}
		if (AMJGFMFCEPA == null)
		{
			AMJGFMFCEPA = MGBILBPFPJF.GHIGJKCOOIO(AJOLKBDEEKI, CBIHNIOPCKJ, BONCLPDJIMF, HBOJFENGGDK);
		}
		uint num = MGBILBPFPJF.BOEJKPDMCBH(NNCOHMGCOJD);
		if (AMJGFMFCEPA.TryGetValue(num, out var value))
		{
			DHNPOBCKALI dataById = LKPKEOCIFAI.MDHNJHFBAIP.GetDataById(NNCOHMGCOJD.GBLJBBBJGDH());
			if (dataById.EPMDHMPOLAN > 10)
			{
				AiPresetShareData.MLMGJKIELBH("ai配置的condition_type超出版本限制，请策划联系程序定制新的代码版本！");
			}
			if (dataById.JIJNMMNECHP > 10)
			{
				AiPresetShareData.MLMGJKIELBH("ai配置的lang_sort超出版本限制，请策划联系程序定制新的代码版本！");
			}
			byte[] bytes = BitConverter.GetBytes((ushort)(value * 1000 + dataById.EPMDHMPOLAN * 100 + dataById.JIJNMMNECHP * 10 + NNCOHMGCOJD.DJBOAIKMGDC()));
			for (int i = 0; i < bytes.Length; i++)
			{
				DMLAAAJAFLL.Add(bytes[i]);
			}
		}
		else
		{
			AiPresetShareData.MLMGJKIELBH($"技能{num}无法正确录入！");
		}
	}

	protected override byte[] LCOBBBDGKOL(List<uint> CJNGNFKPNBF)
	{
		if (AJOLKBDEEKI == 0)
		{
			AiPresetShareData.MLMGJKIELBH("未设置GunInfo，将无法正确获取人形天赋键！");
		}
		BONCLPDJIMF = CJNGNFKPNBF;
		byte b = 0;
		uint[] array = MGBILBPFPJF.GKCNNICEGGN(AJOLKBDEEKI);
		for (int i = 0; i < 8; i++)
		{
			if (array[i] != 0 && CJNGNFKPNBF.Contains(array[i]))
			{
				b |= (byte)(1 << 7 - i);
			}
		}
		return new byte[1] { b };
	}

	public override Dictionary<uint, int> DIPKFPOAKJL(byte[] DMLAAAJAFLL)
	{
		if (AJOLKBDEEKI == 0)
		{
			MLDAFJNLOII(DMLAAAJAFLL);
		}
		uint[] array = MGBILBPFPJF.GKCNNICEGGN(AJOLKBDEEKI);
		int[] array2 = KEOOHEFDIGC.get_Item(AGFLMOJPJHF.TalentLv);
		byte b = DMLAAAJAFLL[array2[0]];
		HBOJFENGGDK = new Dictionary<uint, int>(2);
		for (int i = 6; i < 8; i++)
		{
			int num = b % (0xA ^ (8 - i)) / (0xA ^ (7 - i));
			if (num > 0)
			{
				HBOJFENGGDK.Add(array[i], num);
			}
		}
		return HBOJFENGGDK;
	}

	protected override byte[] JCGNLPFENCE(Dictionary<uint, int> ONHKDLMBIEH)
	{
		if (AJOLKBDEEKI == 0)
		{
			AiPresetShareData.MLMGJKIELBH("未设置GunInfo，将无法正确获取人形天赋键！");
		}
		int num = 0;
		if (ONHKDLMBIEH != null)
		{
			uint[] array = MGBILBPFPJF.GKCNNICEGGN(AJOLKBDEEKI);
			for (int i = 6; i < 8; i++)
			{
				if (array[i] != 0 && ONHKDLMBIEH.TryGetValue(array[i], out var value))
				{
					num += value * (0xA ^ (7 - i));
				}
			}
		}
		return new byte[1] { (byte)num };
	}
}
