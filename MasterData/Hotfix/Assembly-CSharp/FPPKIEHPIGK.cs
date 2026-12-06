using System;
using System.Collections.Generic;
using Google.Protobuf.Collections;

public abstract class FPPKIEHPIGK
{
	protected uint AJOLKBDEEKI;

	protected uint CBIHNIOPCKJ;

	protected List<uint> BONCLPDJIMF;

	protected Dictionary<uint, int> HBOJFENGGDK;

	protected Dictionary<uint, uint> AMJGFMFCEPA;

	public abstract byte IAFJDOGNNLM { get; }

	protected abstract Dictionary<AGFLMOJPJHF, int[]> KEOOHEFDIGC { get; }

	public byte JFEMOLAGPKP(byte[] DMLAAAJAFLL)
	{
		int[] array = KEOOHEFDIGC.get_Item(AGFLMOJPJHF.Setting);
		return DMLAAAJAFLL[array[0]];
	}

	public virtual uint MLDAFJNLOII(byte[] DMLAAAJAFLL)
	{
		int[] array = KEOOHEFDIGC.get_Item(AGFLMOJPJHF.GunInfo);
		ushort num = BitConverter.ToUInt16(DMLAAAJAFLL, array[0]);
		AJOLKBDEEKI = (uint)(num / 10);
		CBIHNIOPCKJ = (uint)(num % 10);
		return MGBILBPFPJF.MLDAFJNLOII(AJOLKBDEEKI, CBIHNIOPCKJ);
	}

	public virtual void PKBKGFGNFBL<T>(AGFLMOJPJHF EFKLPICPEEE, T IMBDBDFDNLH, ref List<byte> DMLAAAJAFLL)
	{
		if (KEOOHEFDIGC == null || !KEOOHEFDIGC.TryGetValue(EFKLPICPEEE, out var value))
		{
			AiPresetShareData.MLMGJKIELBH("未正确设置PropertyRange！");
			return;
		}
		int num = value[0] + value[1];
		byte[] array = null;
		switch (EFKLPICPEEE)
		{
		default:
			return;
		case AGFLMOJPJHF.GunInfo:
			if (IMBDBDFDNLH is ushort value2)
			{
				array = BitConverter.GetBytes(value2);
			}
			break;
		case AGFLMOJPJHF.Talents:
			if (IMBDBDFDNLH is List<uint> cJNGNFKPNBF)
			{
				array = LCOBBBDGKOL(cJNGNFKPNBF);
			}
			break;
		case AGFLMOJPJHF.TalentLv:
			if (IMBDBDFDNLH is Dictionary<uint, int> oNHKDLMBIEH)
			{
				array = JCGNLPFENCE(oNHKDLMBIEH);
			}
			break;
		case AGFLMOJPJHF.Setting:
			if (IMBDBDFDNLH is uint num2)
			{
				array = new byte[1] { (byte)num2 };
			}
			break;
		case AGFLMOJPJHF.PresetList:
		{
			if (IMBDBDFDNLH == null || !(IMBDBDFDNLH is RepeatedField<MLMMPABNOGP> repeatedField))
			{
				break;
			}
			List<byte> DMLAAAJAFLL2 = new List<byte>();
			foreach (MLMMPABNOGP item in repeatedField)
			{
				EGOGAPGDKJL(item, ref DMLAAAJAFLL2);
			}
			array = DMLAAAJAFLL2.ToArray();
			num = value[0] + array.Length;
			break;
		}
		}
		if (DMLAAAJAFLL.Count < num)
		{
			for (int i = DMLAAAJAFLL.Count; i <= num; i++)
			{
				DMLAAAJAFLL.Add(0);
			}
		}
		if (array != null)
		{
			for (int j = 0; j < array.Length; j++)
			{
				DMLAAAJAFLL.set_Item(value[0] + j, array[j]);
			}
		}
	}

	public virtual Dictionary<uint, int> DIPKFPOAKJL(byte[] DMLAAAJAFLL)
	{
		return new Dictionary<uint, int>();
	}

	public virtual List<uint> GHPEODIDHAF(byte[] DMLAAAJAFLL)
	{
		return new List<uint>();
	}

	protected abstract byte[] LCOBBBDGKOL(List<uint> CJNGNFKPNBF);

	protected abstract void EGOGAPGDKJL(MLMMPABNOGP NNCOHMGCOJD, ref List<byte> DMLAAAJAFLL);

	protected FPPKIEHPIGK()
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

	public abstract List<MLMMPABNOGP> FDDGLFNJIBK(byte[] DMLAAAJAFLL);

	public virtual void PJBKOJGDLMI(uint GLMHFKJLMDP, uint MFEDIPDEJIO, ref List<byte> DMLAAAJAFLL)
	{
		AJOLKBDEEKI = GLMHFKJLMDP;
		if (MFEDIPDEJIO > 10)
		{
			MFEDIPDEJIO = MFEDIPDEJIO % 100 - 1;
		}
		CBIHNIOPCKJ = MFEDIPDEJIO;
		ushort iMBDBDFDNLH = (ushort)(GLMHFKJLMDP * 10 + MFEDIPDEJIO);
		PKBKGFGNFBL(AGFLMOJPJHF.GunInfo, iMBDBDFDNLH, ref DMLAAAJAFLL);
	}

	protected abstract byte[] JCGNLPFENCE(Dictionary<uint, int> ONHKDLMBIEH);

	public virtual uint LDIAODDCMCN(byte[] DMLAAAJAFLL)
	{
		int[] array = KEOOHEFDIGC.get_Item(AGFLMOJPJHF.GunInfo);
		ushort num = BitConverter.ToUInt16(DMLAAAJAFLL, array[0]);
		AJOLKBDEEKI = (uint)(num / 10);
		CBIHNIOPCKJ = (uint)(num % 10);
		return AJOLKBDEEKI;
	}
}
