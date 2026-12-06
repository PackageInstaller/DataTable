using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class EDKIFPKEJCF : global::MMAJNENNFBA<EDKIFPKEJCF>
{
	private HashSet<string> IEADOGMPAPA = new HashSet<string>();

	private List<string> EBPOMDHFHJO = new List<string>();

	private HashSet<MFIGHDBBMCJ> OFMPLGPHBOM = new HashSet<MFIGHDBBMCJ>();

	private ulong FEGEJKKINKF;

	private Dictionary<string, MFIGHDBBMCJ> NGMHDMCJKEJ = new Dictionary<string, MFIGHDBBMCJ>(100);

	private List<string> KGKCMOMFFDI = new List<string>(10);

	private MFIGHDBBMCJ OCJJGAOBAFC;

	private Dictionary<uint, HashSet<string>> JGGJEMNPAMH = new Dictionary<uint, HashSet<string>>(50);

	public ulong GAACFDDABOI => FEGEJKKINKF;

	public override void HDEEKGGDAHK()
	{
		DDDPMBCOILH();
	}

	private void DEIHOBAEPIL(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		while (CBJNHMPKKCN != null && !CBJNHMPKKCN.HAJIDHAOLJF && CBJNHMPKKCN.FLBPHLBFBFO)
		{
			MFIGHDBBMCJ nMMILDIJDLE = CBJNHMPKKCN.NMMILDIJDLE;
			nMMILDIJDLE.LNJIBHAJNFB = true;
			nMMILDIJDLE.GFPAMDNHMFG(CBJNHMPKKCN.IDCDGIOHPGO);
			NGMHDMCJKEJ.Remove(CBJNHMPKKCN.LAIGGDHAOMK);
			MLMEIDAFILE(CBJNHMPKKCN.LAIGGDHAOMK);
			CBJNHMPKKCN = nMMILDIJDLE;
		}
	}

	public void CNBCGACDHHL(uint ACLCIKLAFPD)
	{
		if (!JGGJEMNPAMH.TryGetValue(ACLCIKLAFPD, out var value))
		{
			return;
		}
		foreach (string item in value)
		{
			FFGNBBCJOCD(item);
		}
	}

	private void DDDPMBCOILH()
	{
		OALIBFFGCEJ();
		AIDBPEKPHLN();
	}

	public void PPHOFDFIPKM(LGJFCFDAGDJ MJCCABIHPKF)
	{
		KMMHMAJEAPO(MJCCABIHPKF.PLKEMDLEAEJ);
	}

	public void NIHOFCBKNGI(string JOKMLKMJMFD)
	{
		if (string.IsNullOrEmpty(JOKMLKMJMFD))
		{
			Debug.LogError("Can Not Dirty Empty RedPoint Path");
			return;
		}
		MFIGHDBBMCJ mFIGHDBBMCJ = OCBFCECEKHL(JOKMLKMJMFD);
		if (mFIGHDBBMCJ == null)
		{
			Debug.LogErrorFormat("RedPoint Manager Not Register RedPoint Info : {0}", JOKMLKMJMFD);
		}
		else
		{
			mFIGHDBBMCJ.LNJIBHAJNFB = true;
			MHDKLENGKGJ(mFIGHDBBMCJ);
		}
	}

	public bool GEBELMHDJBE(uint ACLCIKLAFPD)
	{
		if (!JGGJEMNPAMH.TryGetValue(ACLCIKLAFPD, out var value))
		{
			return false;
		}
		using (HashSet<string>.Enumerator enumerator = value.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				return POEINPAEPKN(current);
			}
		}
		return false;
	}

	public void AFFIHOGGFNA()
	{
		foreach (KeyValuePair<string, MFIGHDBBMCJ> item in NGMHDMCJKEJ)
		{
			item.Value.LNJIBHAJNFB = false;
		}
		IEADOGMPAPA.Clear();
		OFMPLGPHBOM.Clear();
	}

	public void ICPFKGDAFPK(string JOKMLKMJMFD, Action<string, int> LBMGENDDBAI)
	{
		if (string.IsNullOrEmpty(JOKMLKMJMFD))
		{
			Debug.LogError("Can not Bind Empty Path:" + JOKMLKMJMFD);
			return;
		}
		MFIGHDBBMCJ mFIGHDBBMCJ = BKDEMPCABKJ(JOKMLKMJMFD);
		if (mFIGHDBBMCJ == null)
		{
			Debug.LogError("Can not Find RedPoint Node Path:" + JOKMLKMJMFD);
		}
		else
		{
			mFIGHDBBMCJ.IGIKOLDFCDG(LBMGENDDBAI);
		}
	}

	public void HHHJIEFHFPB()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0007: Stack underflow*/ > checked(/*Error near IL_0002: Stack underflow*/ * 4))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Invalid field token*/;
	}

	public void FFGNBBCJOCD(string JOKMLKMJMFD)
	{
		MFIGHDBBMCJ mFIGHDBBMCJ = OCBFCECEKHL(JOKMLKMJMFD);
		if (mFIGHDBBMCJ != null && mFIGHDBBMCJ.ACLCIKLAFPD != 0 && mFIGHDBBMCJ.BPKBEEDKILM)
		{
			mFIGHDBBMCJ.POCNHPBALGK();
		}
	}

	private void KOFLGIPHCFA(MFIGHDBBMCJ CBJNHMPKKCN, bool JHADIBICIJG = false)
	{
		if (!CBJNHMPKKCN.HAJIDHAOLJF)
		{
			if (JHADIBICIJG)
			{
				CBJNHMPKKCN.JGJIODNDMON(KAFPNLFOCHP: true, HGINAFNHHAC: false);
			}
			else
			{
				CBJNHMPKKCN.INADLADDJKH();
			}
			if (CBJNHMPKKCN.NMMILDIJDLE != null)
			{
				KOFLGIPHCFA(CBJNHMPKKCN.NMMILDIJDLE, JHADIBICIJG: true);
			}
			OFMPLGPHBOM.Add(CBJNHMPKKCN);
		}
	}

	public bool HIIEBPJCGFN(string JOKMLKMJMFD)
	{
		return KNNDKJODPIM(JOKMLKMJMFD) > 0;
	}

	private static void MHDKLENGKGJ(MFIGHDBBMCJ NMHIDLMLBHE)
	{
		if (NMHIDLMLBHE.DPOGGFKLJLI == null || NMHIDLMLBHE.DPOGGFKLJLI.Count == 0)
		{
			return;
		}
		foreach (MFIGHDBBMCJ value in NMHIDLMLBHE.DPOGGFKLJLI.Values)
		{
			value.LNJIBHAJNFB = true;
			MHDKLENGKGJ(value);
		}
	}

	public bool OLAHHGMIAMM(PLKEMDLEAEJ GBELCPMEDBB)
	{
		if ((FEGEJKKINKF & 1) == 0)
		{
			return false;
		}
		return (FEGEJKKINKF & (ulong)(1L << (int)GBELCPMEDBB)) != 0;
	}

	public void MJNIGOHANIC(string JOKMLKMJMFD, Action<string, int> LBMGENDDBAI)
	{
		MFIGHDBBMCJ mFIGHDBBMCJ = OCBFCECEKHL(JOKMLKMJMFD);
		if (mFIGHDBBMCJ != null)
		{
			mFIGHDBBMCJ.FMLMHBDEDPL(LBMGENDDBAI);
			DEIHOBAEPIL(mFIGHDBBMCJ);
		}
	}

	private void BEKCDFLIIBN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA == null || !(DKMPBDOFJNA.NGKDJOAJPGD is uint))
		{
			return;
		}
		uint num = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (num == 0 || !JGGJEMNPAMH.TryGetValue(num, out var value) || value == null)
		{
			return;
		}
		foreach (string item in value)
		{
			EFNKABBDJLN(item);
		}
	}

	public override void AOLIBMFIGEL()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1045u, BEKCDFLIIBN);
	}

	private void ADNDBPHEMKD(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		CBJNHMPKKCN?.EEPPDLNBIKJ();
	}

	public int KNNDKJODPIM(string JOKMLKMJMFD)
	{
		if (!NGMHDMCJKEJ.TryGetValue(JOKMLKMJMFD, out var value))
		{
			return 0;
		}
		return value.INADLADDJKH();
	}

	private void AIDBPEKPHLN()
	{
		if (OFMPLGPHBOM.Count != 0)
		{
			HashSet<MFIGHDBBMCJ>.Enumerator enumerator = OFMPLGPHBOM.GetEnumerator();
			while (enumerator.MoveNext())
			{
				MFIGHDBBMCJ current = enumerator.Current;
				ADNDBPHEMKD(current);
				IEADOGMPAPA.Remove(current.LAIGGDHAOMK);
			}
			OFMPLGPHBOM.Clear();
		}
	}

	public bool POEINPAEPKN(string JOKMLKMJMFD)
	{
		MFIGHDBBMCJ mFIGHDBBMCJ = OCBFCECEKHL(JOKMLKMJMFD);
		if (mFIGHDBBMCJ == null)
		{
			return false;
		}
		if (mFIGHDBBMCJ.ACLCIKLAFPD == 0 || !mFIGHDBBMCJ.BPKBEEDKILM)
		{
			return false;
		}
		return mFIGHDBBMCJ.GGHBPPOLGAP();
	}

	public void EFNKABBDJLN(string JOKMLKMJMFD)
	{
		if (string.IsNullOrEmpty(JOKMLKMJMFD))
		{
			Debug.LogError("Can Not Dirty Empty RedPoint Path");
			return;
		}
		MFIGHDBBMCJ mFIGHDBBMCJ = OCBFCECEKHL(JOKMLKMJMFD);
		if (mFIGHDBBMCJ == null)
		{
			Debug.LogErrorFormat("RedPoint Manager Not Register RedPoint Info : {0}", JOKMLKMJMFD);
		}
		else
		{
			mFIGHDBBMCJ.LNJIBHAJNFB = true;
		}
	}

	public void JKDOOKCMGPO()
	{
		foreach (KeyValuePair<string, MFIGHDBBMCJ> item in NGMHDMCJKEJ)
		{
			item.Value.LNJIBHAJNFB = true;
		}
	}

	public void MLMEIDAFILE(string LAIGGDHAOMK)
	{
		IEADOGMPAPA.Remove(LAIGGDHAOMK);
	}

	public override void CLOLOIGJNFF()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1045u, BEKCDFLIIBN);
	}

	public MFIGHDBBMCJ OCBFCECEKHL(string JOKMLKMJMFD)
	{
		return BKDEMPCABKJ(JOKMLKMJMFD, NJHOOKGFIDN: false);
	}

	public void KMMHMAJEAPO(ulong GBELCPMEDBB)
	{
		ulong num = 9223372036854775808uL;
		if ((GBELCPMEDBB & num) == 0)
		{
			FEGEJKKINKF = ulong.MaxValue;
		}
		else
		{
			FEGEJKKINKF = GBELCPMEDBB;
		}
	}

	public void CHBLHFDLFMF(string JOKMLKMJMFD)
	{
		if (string.IsNullOrEmpty(JOKMLKMJMFD))
		{
			Debug.LogError("Can Not Dirty Empty RedPoint Path");
			return;
		}
		MFIGHDBBMCJ mFIGHDBBMCJ = OCBFCECEKHL(JOKMLKMJMFD);
		if (mFIGHDBBMCJ == null)
		{
			Debug.LogErrorFormat("RedPoint Manager Not Register RedPoint Info : {0}", JOKMLKMJMFD);
		}
		else
		{
			mFIGHDBBMCJ.LNJIBHAJNFB = true;
			MEBMJCKCBMF(mFIGHDBBMCJ);
		}
	}

	public override void ClearSysData()
	{
		NGMHDMCJKEJ.Clear();
		JGGJEMNPAMH.Clear();
		OCJJGAOBAFC = null;
		IEADOGMPAPA.Clear();
		OFMPLGPHBOM.Clear();
	}

	public MFIGHDBBMCJ HBADCEFODGB(string JOKMLKMJMFD, Func<MFIGHDBBMCJ, int> LBMGENDDBAI, uint ACLCIKLAFPD = 0u, bool BPKBEEDKILM = false, object LCHDHKPOFMB = null)
	{
		MFIGHDBBMCJ mFIGHDBBMCJ = BKDEMPCABKJ(JOKMLKMJMFD);
		mFIGHDBBMCJ.GLOMABFJPLO = LBMGENDDBAI;
		mFIGHDBBMCJ.LNJIBHAJNFB = false;
		mFIGHDBBMCJ.ACLCIKLAFPD = ACLCIKLAFPD;
		mFIGHDBBMCJ.BPKBEEDKILM = BPKBEEDKILM;
		mFIGHDBBMCJ.LCHDHKPOFMB = LCHDHKPOFMB;
		if (ACLCIKLAFPD != 0)
		{
			if (!JGGJEMNPAMH.TryGetValue(ACLCIKLAFPD, out var value))
			{
				value = new HashSet<string>();
				JGGJEMNPAMH.set_Item(ACLCIKLAFPD, value);
			}
			value.Add(JOKMLKMJMFD);
		}
		return mFIGHDBBMCJ;
	}

	public void BPPPLLEIOLJ(string JOKMLKMJMFD)
	{
		if (!NGMHDMCJKEJ.TryGetValue(JOKMLKMJMFD, out var value))
		{
			return;
		}
		value.GLOMABFJPLO = null;
		value.LCHDHKPOFMB = null;
		value.BPKBEEDKILM = false;
		value.LNJIBHAJNFB = true;
		if (value.ACLCIKLAFPD != 0)
		{
			if (JGGJEMNPAMH.TryGetValue(value.ACLCIKLAFPD, out var value2))
			{
				value2.Remove(JOKMLKMJMFD);
			}
			value.ACLCIKLAFPD = 0u;
		}
		DEIHOBAEPIL(value);
	}

	public void ONJKDLINMNM(PLKEMDLEAEJ GBELCPMEDBB, bool LNNJAJPDCIK)
	{
		if (!OLAHHGMIAMM(GBELCPMEDBB).Equals(LNNJAJPDCIK))
		{
			if (LNNJAJPDCIK)
			{
				FEGEJKKINKF |= (ulong)(1L << (int)GBELCPMEDBB);
			}
			else
			{
				FEGEJKKINKF &= (ulong)(~(1L << (int)GBELCPMEDBB));
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(42550u, null, GBELCPMEDBB);
		}
	}

	public void LMNOLKGBGCE()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and Obj
		if (/*Error near IL_0007: Stack underflow*/ > (/*Error near IL_0002: Stack underflow*/ & 3))
		{
			/*Error: Invalid branch target*/;
		}
		if ((object)/*Error near IL_000a: Stack underflow*/ != ((object[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private void OALIBFFGCEJ()
	{
		if (IEADOGMPAPA.Count == 0)
		{
			return;
		}
		EBPOMDHFHJO.Clear();
		foreach (string item in IEADOGMPAPA)
		{
			EBPOMDHFHJO.Add(item);
		}
		foreach (string item2 in EBPOMDHFHJO)
		{
			MFIGHDBBMCJ mFIGHDBBMCJ = OCBFCECEKHL(item2);
			if (mFIGHDBBMCJ != null)
			{
				float time = Time.time;
				if (!(time < mFIGHDBBMCJ.FCHIGLJAMEH + 0.2f) || !(time < mFIGHDBBMCJ.GBFIFEENHNL + 1f))
				{
					KOFLGIPHCFA(mFIGHDBBMCJ);
				}
			}
		}
		EBPOMDHFHJO.Clear();
	}

	private MFIGHDBBMCJ BKDEMPCABKJ(string JOKMLKMJMFD, bool NJHOOKGFIDN = true)
	{
		if (string.IsNullOrEmpty(JOKMLKMJMFD))
		{
			return null;
		}
		if (NGMHDMCJKEJ.TryGetValue(JOKMLKMJMFD, out var value))
		{
			return value;
		}
		if (!NJHOOKGFIDN)
		{
			return null;
		}
		JOKMLKMJMFD.HGGNJNBKPCG(KGKCMOMFFDI, '/');
		if (KGKCMOMFFDI.Count == 0)
		{
			return null;
		}
		if (OCJJGAOBAFC == null)
		{
			OCJJGAOBAFC = new MFIGHDBBMCJ();
			OCJJGAOBAFC.HAJIDHAOLJF = true;
		}
		MFIGHDBBMCJ mFIGHDBBMCJ = OCJJGAOBAFC;
		for (int i = 0; i < KGKCMOMFFDI.Count; i++)
		{
			string text = KGKCMOMFFDI.get_Item(i);
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			MFIGHDBBMCJ mFIGHDBBMCJ2 = mFIGHDBBMCJ.LONAFOFADDI(text);
			if (mFIGHDBBMCJ2 == null)
			{
				mFIGHDBBMCJ2 = mFIGHDBBMCJ.OGGJBHGOCNC(text);
				NGMHDMCJKEJ.set_Item(mFIGHDBBMCJ2.LAIGGDHAOMK, mFIGHDBBMCJ2);
			}
			mFIGHDBBMCJ = mFIGHDBBMCJ2;
		}
		if (mFIGHDBBMCJ == OCJJGAOBAFC)
		{
			Debug.LogError($"Create RedPoint Error:{JOKMLKMJMFD}");
			return null;
		}
		return mFIGHDBBMCJ;
	}

	private static void MEBMJCKCBMF(MFIGHDBBMCJ NMHIDLMLBHE)
	{
		while (NMHIDLMLBHE != null)
		{
			NMHIDLMLBHE.LNJIBHAJNFB = true;
			NMHIDLMLBHE = NMHIDLMLBHE.NMMILDIJDLE;
		}
	}

	public void PNIILJALJIK(string LAIGGDHAOMK)
	{
		if (!string.IsNullOrEmpty(LAIGGDHAOMK))
		{
			IEADOGMPAPA.Add(LAIGGDHAOMK);
		}
	}
}
