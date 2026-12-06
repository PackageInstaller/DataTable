using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BKELKDEIPJL
{
	public class MNNILNIAKOC
	{
		private List<FMFIMPKJNHH> IABHBEAKBCJ = new List<FMFIMPKJNHH>();

		private List<Renderer> DPNHHLIOEKH = new List<Renderer>();

		private List<Material> BGIMEOIEOCB = new List<Material>();

		private static readonly int EAGMPPPGIAH = Shader.PropertyToID("_AdditionalAlpha");

		private static readonly int BILBJGOLOPE = Shader.PropertyToID("_Alpha");

		private float KFPENCBOHID;

		private float EGPAFLAIMMP = 1f;

		private float MOODHJBAIGF;

		private int BOFICNPKDFJ;

		public void NIJCKENBIHJ()
		{
			IABHBEAKBCJ.Clear();
			GGMBBFPLMHH();
			DPNHHLIOEKH.Clear();
		}

		public void CCNLLCJAFGK()
		{
			DPNHHLIOEKH.Clear();
			for (int i = 0; i < IABHBEAKBCJ.Count; i++)
			{
				Renderer[] array = IABHBEAKBCJ.get_Item(i).DFGEHJCBKOF<Renderer>();
				for (int j = 0; j < array.Length; j++)
				{
					DPNHHLIOEKH.Add(array[j]);
					BGIMEOIEOCB.Add(array[j].material);
				}
			}
		}

		public void KPCBIGPMEIM(FMFIMPKJNHH OEHBJHOIKDN)
		{
			IABHBEAKBCJ.Add(OEHBJHOIKDN);
		}

		public void KKFELCLEJPP(float HNCOOLDLPDC)
		{
			HNCOOLDLPDC = 1f - 2f * CGEMHMDNGBH.GILFOBPFLDA(HNCOOLDLPDC - 0.5f);
			foreach (Renderer item in DPNHHLIOEKH)
			{
				if (!(item == null))
				{
					item.material.SetFloat(EAGMPPPGIAH, HNCOOLDLPDC);
					item.material.SetFloat(BILBJGOLOPE, HNCOOLDLPDC);
				}
			}
		}

		public void FPNPPHIPMGF(bool ECACABAAFDJ)
		{
			foreach (FMFIMPKJNHH item in IABHBEAKBCJ)
			{
				item.ABDJHMBFMBN(ECACABAAFDJ);
			}
		}

		public void GPNFPMLCOFO()
		{
			CCNLLCJAFGK();
		}

		public void GGMBBFPLMHH()
		{
			if (DPNHHLIOEKH == null)
			{
				return;
			}
			foreach (Renderer item in DPNHHLIOEKH)
			{
				if (!(item == null))
				{
					item.material.SetFloat(EAGMPPPGIAH, 1f);
					item.material.SetFloat(BILBJGOLOPE, 1f);
				}
			}
		}

		public bool AAENBJJGMPI(List<uint> JDOFOPPCLDE)
		{
			bool result = false;
			foreach (FMFIMPKJNHH item in IABHBEAKBCJ)
			{
				if (item.AAENBJJGMPI(JDOFOPPCLDE))
				{
					result = true;
					break;
				}
			}
			return result;
		}
	}

	[CompilerGenerated]
	private sealed class GLMAAOKCIOJ
	{
		public FMFIMPKJNHH sceneGridsEffect;

		public GLMAAOKCIOJ()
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

		internal bool CAPMANNEAGM(uint x)
		{
			return sceneGridsEffect.CELKBGMJPAE().Contains(x);
		}
	}

	private List<FMFIMPKJNHH> IABHBEAKBCJ = new List<FMFIMPKJNHH>();

	private List<uint> EJLILJMHNFH = new List<uint>();

	private List<MNNILNIAKOC> GFAKJNCINKN = new List<MNNILNIAKOC>();

	private Action DNNBCNHFHEF;

	private MNNILNIAKOC KADIMNNIPIM;

	private bool GBEMFFPEMNO;

	private bool HJLMLBGFAGP;

	private float FGDPJLKFBJP = 0.3f;

	private float MFKGHDMJNFD;

	private float KFPENCBOHID;

	private float EGPAFLAIMMP = 1.4f;

	private float MOODHJBAIGF;

	private float LPKDEBKHAGI = 0.1f;

	private int BOFICNPKDFJ;

	private bool NCPDNAOHPOK;

	private void BIOGLCEDIIL()
	{
		for (int i = 0; i < GFAKJNCINKN.Count; i++)
		{
			MNNILNIAKOC mNNILNIAKOC = GFAKJNCINKN.get_Item(i);
			if (i == BOFICNPKDFJ)
			{
				KADIMNNIPIM = mNNILNIAKOC;
				KADIMNNIPIM.KKFELCLEJPP(0f);
				mNNILNIAKOC.FPNPPHIPMGF(ECACABAAFDJ: true);
			}
			else
			{
				mNNILNIAKOC.FPNPPHIPMGF(ECACABAAFDJ: false);
				mNNILNIAKOC.KKFELCLEJPP(0f);
			}
		}
	}

	private float OLOGAJCFGGI()
	{
		if (KFPENCBOHID > MOODHJBAIGF)
		{
			return (KFPENCBOHID - MOODHJBAIGF) * 1f / (EGPAFLAIMMP - FGDPJLKFBJP);
		}
		return 0f;
	}

	[CompilerGenerated]
	private void BFJNNBFHGFF()
	{
		KKFELCLEJPP(OLOGAJCFGGI());
	}

	public void NIJCKENBIHJ()
	{
		IABHBEAKBCJ.Clear();
		GGMBBFPLMHH();
		foreach (MNNILNIAKOC item in GFAKJNCINKN)
		{
			item.NIJCKENBIHJ();
		}
		GFAKJNCINKN.Clear();
	}

	public void BPFPOABDLCD(uint ADGAEJOCILH)
	{
		foreach (FMFIMPKJNHH item in IABHBEAKBCJ)
		{
			if (item.IIDABEEKBHL(ADGAEJOCILH))
			{
				item.EFNKABBDJLN();
			}
		}
	}

	public void KKFELCLEJPP(float HNCOOLDLPDC)
	{
		KADIMNNIPIM?.KKFELCLEJPP(HNCOOLDLPDC);
	}

	public void GPNFPMLCOFO()
	{
		GFAKJNCINKN.Clear();
		EMDMDMOKFBE(IABHBEAKBCJ.Count - 1);
	}

	public void PADJHECFOCO()
	{
		BOFICNPKDFJ = 0;
		KFPENCBOHID = 0f;
		if (GFAKJNCINKN.Count > 1)
		{
			BIOGLCEDIIL();
			NCPDNAOHPOK = true;
			DNNBCNHFHEF = () =>
			{
				KKFELCLEJPP(OLOGAJCFGGI());
			};
		}
		else
		{
			NCPDNAOHPOK = false;
			DNNBCNHFHEF = null;
			GFAKJNCINKN.get_Item(0).GGMBBFPLMHH();
			GFAKJNCINKN.get_Item(0).FPNPPHIPMGF(ECACABAAFDJ: true);
		}
	}

	public bool IIDABEEKBHL(List<uint> JDOFOPPCLDE)
	{
		if (JDOFOPPCLDE == null || IABHBEAKBCJ == null)
		{
			return false;
		}
		if (IABHBEAKBCJ.Count == 0 || JDOFOPPCLDE.Count == 0)
		{
			return false;
		}
		using (List<FMFIMPKJNHH>.Enumerator enumerator = IABHBEAKBCJ.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GLMAAOKCIOJ CS_0024_003C_003E8__locals2 = new GLMAAOKCIOJ();
				CS_0024_003C_003E8__locals2.sceneGridsEffect = enumerator.Current;
				if (JDOFOPPCLDE.Where((uint x) => CS_0024_003C_003E8__locals2.sceneGridsEffect.CELKBGMJPAE().Contains(x)).ToList().Count > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void LHHNLIMKJJO(float GCNNILCAMAF)
	{
		if (!NCPDNAOHPOK)
		{
			return;
		}
		if (HJLMLBGFAGP)
		{
			KKFELCLEJPP(0.5f);
			MFKGHDMJNFD += GCNNILCAMAF;
			if (MFKGHDMJNFD > FGDPJLKFBJP)
			{
				HJLMLBGFAGP = false;
			}
			return;
		}
		if (GBEMFFPEMNO)
		{
			KFPENCBOHID += GCNNILCAMAF;
			if (KFPENCBOHID > LPKDEBKHAGI)
			{
				KFPENCBOHID = 0f;
				GBEMFFPEMNO = false;
			}
			return;
		}
		if (DNNBCNHFHEF != null)
		{
			DNNBCNHFHEF();
		}
		if (OLOGAJCFGGI() >= 0.5f && !HJLMLBGFAGP && MFKGHDMJNFD < FGDPJLKFBJP)
		{
			HJLMLBGFAGP = true;
			return;
		}
		KFPENCBOHID += GCNNILCAMAF;
		if (KFPENCBOHID - (EGPAFLAIMMP - FGDPJLKFBJP) > 0f)
		{
			LCDBHOGBAPJ();
			KFPENCBOHID = 0f;
			MFKGHDMJNFD = 0f;
			GBEMFFPEMNO = true;
			HJLMLBGFAGP = false;
		}
	}

	public void KPCBIGPMEIM(FMFIMPKJNHH OEHBJHOIKDN)
	{
		IABHBEAKBCJ.Add(OEHBJHOIKDN);
		EJLILJMHNFH.AddRange(OEHBJHOIKDN.CELKBGMJPAE());
	}

	public void EMDMDMOKFBE(int JCECOLIPJCB)
	{
		MNNILNIAKOC mNNILNIAKOC = new MNNILNIAKOC();
		FMFIMPKJNHH oEHBJHOIKDN = IABHBEAKBCJ.get_Item(JCECOLIPJCB);
		mNNILNIAKOC.KPCBIGPMEIM(oEHBJHOIKDN);
		int num = JCECOLIPJCB - 1;
		if (num >= 0)
		{
			for (int num2 = num; num2 >= 0; num2--)
			{
				if (!mNNILNIAKOC.AAENBJJGMPI(IABHBEAKBCJ.get_Item(num2).CELKBGMJPAE()))
				{
					mNNILNIAKOC.KPCBIGPMEIM(IABHBEAKBCJ.get_Item(num2));
					if (num > 0)
					{
						List<FMFIMPKJNHH> iABHBEAKBCJ = IABHBEAKBCJ;
						int index = num2;
						List<FMFIMPKJNHH> iABHBEAKBCJ2 = IABHBEAKBCJ;
						int index2 = num;
						FMFIMPKJNHH fMFIMPKJNHH = IABHBEAKBCJ.get_Item(num);
						FMFIMPKJNHH fMFIMPKJNHH2 = IABHBEAKBCJ.get_Item(num2);
						FMFIMPKJNHH fMFIMPKJNHH3;
						iABHBEAKBCJ.set_Item(index, fMFIMPKJNHH3 = fMFIMPKJNHH);
						iABHBEAKBCJ2.set_Item(index2, fMFIMPKJNHH3 = fMFIMPKJNHH2);
						num--;
					}
				}
			}
		}
		mNNILNIAKOC.GPNFPMLCOFO();
		GFAKJNCINKN.Add(mNNILNIAKOC);
		if (num >= 0)
		{
			EMDMDMOKFBE(num);
		}
	}

	public void GGMBBFPLMHH()
	{
		foreach (MNNILNIAKOC item in GFAKJNCINKN)
		{
			item.GGMBBFPLMHH();
		}
	}

	private void LCDBHOGBAPJ()
	{
		if (BOFICNPKDFJ >= GFAKJNCINKN.Count - 1)
		{
			BOFICNPKDFJ = 0;
		}
		else
		{
			BOFICNPKDFJ++;
		}
		BIOGLCEDIIL();
	}
}
