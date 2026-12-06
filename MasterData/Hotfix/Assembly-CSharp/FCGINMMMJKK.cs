using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public sealed class FCGINMMMJKK : IDisposable
{
	private readonly COGIONIMADL[] BMFMLAFJHHK;

	private bool LOALNFOHCMF;

	[CompilerGenerated]
	private readonly COGIONIMADL BDBOBEAHIHJ__BackingField;

	[CompilerGenerated]
	private readonly COGIONIMADL HMMNDFHBHMH__BackingField;

	[CompilerGenerated]
	private JFHIHOGNLCF CEJAJEOGDAL__BackingField;

	public COGIONIMADL GJKHCGKCLKL
	{
		[CompilerGenerated]
		get
		{
			return BDBOBEAHIHJ__BackingField;
		}
	}

	public COGIONIMADL AMIBNKJIIPM
	{
		[CompilerGenerated]
		get
		{
			return HMMNDFHBHMH__BackingField;
		}
	}

	public int ELOMBDDELNA => BMFMLAFJHHK.Length;

	public JFHIHOGNLCF BJHCINKIEBB
	{
		[CompilerGenerated]
		get
		{
			return CEJAJEOGDAL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CEJAJEOGDAL__BackingField = value;
		}
	}

	public void Dispose()
	{
		if (!LOALNFOHCMF)
		{
			LOALNFOHCMF = true;
			BJHCINKIEBB?.Dispose();
		}
	}

	public COGIONIMADL GAPFIKNMGJN(int JFDBEBMJNEE)
	{
		return BMFMLAFJHHK[JFDBEBMJNEE];
	}

	public void OJPJMNEAKEM()
	{
		if (LOALNFOHCMF || BJHCINKIEBB != null)
		{
			throw new InvalidOperationException("齐射标记只能开始收集一次。");
		}
		BJHCINKIEBB = new JFHIHOGNLCF(this);
	}

	public JFHIHOGNLCF KALMPJGBDFH()
	{
		if (LOALNFOHCMF || BJHCINKIEBB == null)
		{
			throw new InvalidOperationException("必须先消费齐射标记，才能登记或执行成员。");
		}
		return BJHCINKIEBB;
	}

	public FCGINMMMJKK(COGIONIMADL GKDMIBHGCOH, IReadOnlyList<COGIONIMADL> FPIDHNENFLG)
	{
		if (GKDMIBHGCOH == null || FPIDHNENFLG == null || FPIDHNENFLG.Count == 0 || GKDMIBHGCOH.EMAMKCKNDMN == null || GKDMIBHGCOH.EMAMKCKNDMN.PLOJGEPEHHL != FPIDHNENFLG.Count)
		{
			throw new ArgumentException("齐射执行事件必须对应一个完整的消息组。");
		}
		BDBOBEAHIHJ__BackingField = GKDMIBHGCOH;
		BMFMLAFJHHK = new COGIONIMADL[FPIDHNENFLG.Count];
		for (int i = 0; i < FPIDHNENFLG.Count; i++)
		{
			BMFMLAFJHHK[i] = FPIDHNENFLG.get_Item(i);
		}
		HMMNDFHBHMH__BackingField = new COGIONIMADL
		{
			BNFMIPDHKBK = BMFMLAFJHHK[0].BNFMIPDHKBK
		};
	}
}
