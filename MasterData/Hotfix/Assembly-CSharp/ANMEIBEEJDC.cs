using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Battle.BattleAnimator;
using LogEngine;
using Newtonsoft.Json;
using UnityEngine;

public class ANMEIBEEJDC : AKPKMLFLGDP, GBGKODMIKAO, KFINOEEEPJJ
{
	private class FDPBLINIGCB
	{
		public string KBILGOKHGNM;

		public RuntimeAnimatorController JPEAHEAAOLF;

		public bool GKHJNGMKJJD;

		public bool KIFMLOPBLHI;

		public AnimatorOverrideController NFPCMKIMOLO;

		public BattleAnimatorConfig AKFBPHIKGDJ;

		public HashSet<BCCDPFLHLLJ> GKAMANAAHIJ = new HashSet<BCCDPFLHLLJ>();
	}

	[CompilerGenerated]
	private sealed class EEIMIDHEMKA
	{
		public FDPBLINIGCB data;

		public ANMEIBEEJDC _003C_003E4__this;

		public Action<bool> callback;

		public Animator animator;

		public AnimatorOverrideController overrideController;

		public BCCDPFLHLLJ module;

		internal void PFKADNNGCDN(bool success)
		{
			if (data.KIFMLOPBLHI || !_003C_003E4__this.OFFMKMBNDMP)
			{
				callback?.Invoke(obj: false);
			}
			else if (!success)
			{
				NKPCJIMOOLG.HCACLDKOOCC("BattleAnimatorManager: Load config failed for " + animator.name);
				callback?.Invoke(obj: false);
			}
			else
			{
				_003C_003E4__this.HAINCEDOIHH(data, overrideController, data.AKFBPHIKGDJ, module, callback);
			}
		}

		public EEIMIDHEMKA()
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
	private sealed class PLIMDFKCKAO
	{
		public string configPath;

		public Action<bool> callback;

		public FDPBLINIGCB data;

		public PLIMDFKCKAO()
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

		internal void KKEIPGAGAHJ(string path, UnityEngine.Object asset, object userData)
		{
			TextAsset textAsset = asset as TextAsset;
			if (textAsset == null)
			{
				NKPCJIMOOLG.HCACLDKOOCC("BattleAnimatorManager: Load config failed: " + configPath);
				callback?.Invoke(obj: false);
				return;
			}
			try
			{
				data.AKFBPHIKGDJ = JsonConvert.DeserializeObject<BattleAnimatorConfig>(textAsset.text);
				callback?.Invoke(obj: true);
			}
			catch (Exception ex)
			{
				NKPCJIMOOLG.HCACLDKOOCC("BattleAnimatorManager: Deserialize config failed: " + ex.Message);
				callback?.Invoke(obj: false);
			}
			finally
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
			}
		}
	}

	[CompilerGenerated]
	private sealed class MHBKHJFINJI
	{
		public FDPBLINIGCB data;

		public ANMEIBEEJDC _003C_003E4__this;

		public EIBNHHDPMLC pool;

		public int loadedCount;

		public int totalClips;

		public Dictionary<string, AnimationClip> loadedClips;

		public BattleAnimatorConfig config;

		public BattleAnimatorClipConfig clipConfig;

		public Action<bool> callback;

		public BCCDPFLHLLJ module;

		public AnimatorOverrideController overrideController;

		public MHBKHJFINJI()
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
	private sealed class DPJBANKMNCI
	{
		public string clipName;

		public MHBKHJFINJI CS_0024_003C_003E8__locals1;

		internal void EDPOMLNMJEK(string loadedPath, AnimationClip clip)
		{
			int num;
			if (CS_0024_003C_003E8__locals1.data.KIFMLOPBLHI || !CS_0024_003C_003E8__locals1._003C_003E4__this.OFFMKMBNDMP)
			{
				if (clip != null)
				{
					CS_0024_003C_003E8__locals1.pool.FHMKCEGMDNI(clip, loadedPath);
				}
				num = CS_0024_003C_003E8__locals1.loadedCount;
				CS_0024_003C_003E8__locals1.loadedCount = num + 1;
				if (CS_0024_003C_003E8__locals1.loadedCount < CS_0024_003C_003E8__locals1.totalClips)
				{
					return;
				}
				foreach (KeyValuePair<string, AnimationClip> item in CS_0024_003C_003E8__locals1.loadedClips)
				{
					CS_0024_003C_003E8__locals1.pool.FHMKCEGMDNI(item.Value, CS_0024_003C_003E8__locals1.config.EFDMGNHFLEP(CS_0024_003C_003E8__locals1.clipConfig.ClipNameToRealClipPath.get_Item(item.Key)));
				}
				CS_0024_003C_003E8__locals1.loadedClips.Clear();
				CS_0024_003C_003E8__locals1.pool.MKINIKADEOM();
				CS_0024_003C_003E8__locals1.callback?.Invoke(obj: false);
				return;
			}
			if (clip == null)
			{
				NKPCJIMOOLG.HCACLDKOOCC("BattleAnimatorManager: Load clip failed: " + loadedPath);
			}
			else
			{
				CS_0024_003C_003E8__locals1.loadedClips.set_Item(clipName, clip);
			}
			num = CS_0024_003C_003E8__locals1.loadedCount;
			CS_0024_003C_003E8__locals1.loadedCount = num + 1;
			if (CS_0024_003C_003E8__locals1.loadedCount < CS_0024_003C_003E8__locals1.totalClips)
			{
				return;
			}
			if (CS_0024_003C_003E8__locals1.loadedClips.Count != CS_0024_003C_003E8__locals1.totalClips || CS_0024_003C_003E8__locals1.data.GKAMANAAHIJ.Contains(CS_0024_003C_003E8__locals1.module))
			{
				foreach (KeyValuePair<string, AnimationClip> item2 in CS_0024_003C_003E8__locals1.loadedClips)
				{
					CS_0024_003C_003E8__locals1.pool.FHMKCEGMDNI(item2.Value, CS_0024_003C_003E8__locals1.config.EFDMGNHFLEP(CS_0024_003C_003E8__locals1.clipConfig.ClipNameToRealClipPath.get_Item(item2.Key)));
				}
				CS_0024_003C_003E8__locals1.callback?.Invoke(CS_0024_003C_003E8__locals1.data.GKAMANAAHIJ.Contains(CS_0024_003C_003E8__locals1.module));
			}
			else
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.KHFJLJKGIIM(CS_0024_003C_003E8__locals1.overrideController, CS_0024_003C_003E8__locals1.loadedClips, CS_0024_003C_003E8__locals1.data, CS_0024_003C_003E8__locals1.module, CS_0024_003C_003E8__locals1.callback);
			}
		}

		public DPJBANKMNCI()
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

	private static readonly HashSet<BCCDPFLHLLJ> HPJIKDCJDFO = new HashSet<BCCDPFLHLLJ>
	{
		BCCDPFLHLLJ.Idle,
		BCCDPFLHLLJ.Hurt,
		BCCDPFLHLLJ.SpecialMove,
		BCCDPFLHLLJ.Other,
		BCCDPFLHLLJ.UnManager,
		BCCDPFLHLLJ.Common
	};

	private MLGCBFDMNPA BDCLHCGJKNF;

	private Dictionary<Animator, FDPBLINIGCB> BAKEADIDKHH;

	private BFIIGHMGLFJ HHCOIDBDJDE;

	private EIBNHHDPMLC BIDAOKJLHHC;

	private bool OFFMKMBNDMP;

	private readonly bool FIDACIGPOEF;

	private readonly bool KBOFGMJBCIM;

	private float JABJKDMKGCL = -1f;

	public bool FMHDOCKNKHF => OFFMKMBNDMP;

	private bool BMBGEADDJBC(Animator JODIKCJCEIP, out FDPBLINIGCB DMLAAAJAFLL)
	{
		DMLAAAJAFLL = null;
		if (JODIKCJCEIP == null || JODIKCJCEIP.runtimeAnimatorController == null)
		{
			return false;
		}
		if (!BAKEADIDKHH.TryGetValue(JODIKCJCEIP, out DMLAAAJAFLL))
		{
			NKPCJIMOOLG.NHADPLDNKPF("BattleAnimatorManager: Animator " + JODIKCJCEIP.name + " not registered");
			return false;
		}
		return true;
	}

	public void GGMBBFPLMHH(Animator JODIKCJCEIP)
	{
		if (!OFFMKMBNDMP || !KBOFGMJBCIM || JODIKCJCEIP == null || !BAKEADIDKHH.TryGetValue(JODIKCJCEIP, out var value))
		{
			return;
		}
		HashSet<BCCDPFLHLLJ> gKAMANAAHIJ = value.GKAMANAAHIJ;
		if (gKAMANAAHIJ == null || gKAMANAAHIJ.Count == 0)
		{
			return;
		}
		if (FIDACIGPOEF)
		{
			LoggerHelper.Error("BattleAnimatorManager: reset controller controller:" + value.JPEAHEAAOLF.name);
		}
		BattleAnimatorConfig aKFBPHIKGDJ = value.AKFBPHIKGDJ;
		foreach (BCCDPFLHLLJ item in gKAMANAAHIJ)
		{
			if (HPJIKDCJDFO.Contains(item))
			{
				continue;
			}
			if (FIDACIGPOEF)
			{
				LoggerHelper.Error($"BattleAnimatorManager: reset controller controller:{value.JPEAHEAAOLF.name}  module:{item}");
			}
			if (!aKFBPHIKGDJ.ModuleToClipConfig.TryGetValue(item, out var value2))
			{
				continue;
			}
			AnimatorOverrideController nFPCMKIMOLO = value.NFPCMKIMOLO;
			nFPCMKIMOLO.GetOverrides(HHCOIDBDJDE);
			foreach (KeyValuePair<string, string> item2 in value2.ClipNameToRealClipPath)
			{
				AnimationClip animationClip = HHCOIDBDJDE.GGMBBFPLMHH(item2.Key);
				string text = aKFBPHIKGDJ.EFDMGNHFLEP(item2.Value);
				if (FIDACIGPOEF)
				{
					LoggerHelper.Error($"BattleAnimatorManager: ReturnClip:{animationClip.name} path:{text} module:{item} controller:{value.JPEAHEAAOLF.name}");
				}
				BIDAOKJLHHC.FHMKCEGMDNI(animationClip, text);
			}
			nFPCMKIMOLO.ApplyOverrides(HHCOIDBDJDE);
		}
		gKAMANAAHIJ.IntersectWith(HPJIKDCJDFO);
		CPKHPMEOIKN();
	}

	private void KHFJLJKGIIM(AnimatorOverrideController LBDKKCNBCDK, Dictionary<string, AnimationClip> IIJGOGBCIOG, FDPBLINIGCB DMLAAAJAFLL, BCCDPFLHLLJ CDELEFFMPDL, Action<bool> JJKNCOLEFOO)
	{
		LBDKKCNBCDK.GetOverrides(HHCOIDBDJDE);
		foreach (KeyValuePair<string, AnimationClip> item in IIJGOGBCIOG)
		{
			if (FIDACIGPOEF)
			{
				LoggerHelper.Error($"BattleAnimatorManager: Apply clip controller:{DMLAAAJAFLL.JPEAHEAAOLF.name} module:{CDELEFFMPDL} clip:{item.Value.name}");
			}
			HHCOIDBDJDE.HPBNKJPDKIC(item.Key, item.Value);
		}
		LBDKKCNBCDK.ApplyOverrides(HHCOIDBDJDE);
		BPJLNBEGHMP(DMLAAAJAFLL, CDELEFFMPDL);
		JJKNCOLEFOO?.Invoke(obj: true);
	}

	public void GGMBBFPLMHH(Animator JODIKCJCEIP, BCCDPFLHLLJ CDELEFFMPDL)
	{
		if (!OFFMKMBNDMP || !KBOFGMJBCIM || HPJIKDCJDFO.Contains(CDELEFFMPDL) || JODIKCJCEIP == null || !BAKEADIDKHH.TryGetValue(JODIKCJCEIP, out var value))
		{
			return;
		}
		HashSet<BCCDPFLHLLJ> gKAMANAAHIJ = value.GKAMANAAHIJ;
		if (gKAMANAAHIJ == null || !gKAMANAAHIJ.Contains(CDELEFFMPDL))
		{
			return;
		}
		BattleAnimatorConfig aKFBPHIKGDJ = value.AKFBPHIKGDJ;
		if (!aKFBPHIKGDJ.ModuleToClipConfig.TryGetValue(CDELEFFMPDL, out var value2))
		{
			return;
		}
		if (FIDACIGPOEF)
		{
			LoggerHelper.Info($"BattleAnimatorManager: reset module controller:{value.JPEAHEAAOLF.name} module:{CDELEFFMPDL}");
		}
		AnimatorOverrideController nFPCMKIMOLO = value.NFPCMKIMOLO;
		nFPCMKIMOLO.GetOverrides(HHCOIDBDJDE);
		foreach (KeyValuePair<string, string> item in value2.ClipNameToRealClipPath)
		{
			AnimationClip lPGLJLFKGKP = HHCOIDBDJDE.GGMBBFPLMHH(item.Key);
			string lIDCGLCPCMA = aKFBPHIKGDJ.EFDMGNHFLEP(item.Value);
			BIDAOKJLHHC.FHMKCEGMDNI(lPGLJLFKGKP, lIDCGLCPCMA);
		}
		nFPCMKIMOLO.ApplyOverrides(HHCOIDBDJDE);
		gKAMANAAHIJ.Remove(CDELEFFMPDL);
	}

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
		BDCLHCGJKNF = LBAGFFMFJLC as MLGCBFDMNPA;
		if (BDCLHCGJKNF == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("BattleAnimatorManager: render context is null");
			OFFMKMBNDMP = false;
			return;
		}
		if (FIDACIGPOEF)
		{
			LoggerHelper.Info("BattleAnimatorManager: Init");
		}
		BAKEADIDKHH = new Dictionary<Animator, FDPBLINIGCB>();
		HHCOIDBDJDE = new BFIIGHMGLFJ();
		BIDAOKJLHHC = new EIBNHHDPMLC();
	}

	public void CCFKEFFCPOA(Animator JODIKCJCEIP, BCCDPFLHLLJ CDELEFFMPDL, Action<bool> JJKNCOLEFOO)
	{
		EEIMIDHEMKA CS_0024_003C_003E8__locals32 = new EEIMIDHEMKA();
		CS_0024_003C_003E8__locals32._003C_003E4__this = this;
		CS_0024_003C_003E8__locals32.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals32.animator = JODIKCJCEIP;
		CS_0024_003C_003E8__locals32.module = CDELEFFMPDL;
		if (!OFFMKMBNDMP)
		{
			CS_0024_003C_003E8__locals32.callback?.Invoke(obj: false);
			return;
		}
		if (!BMBGEADDJBC(CS_0024_003C_003E8__locals32.animator, out CS_0024_003C_003E8__locals32.data))
		{
			CS_0024_003C_003E8__locals32.callback?.Invoke(obj: false);
			return;
		}
		if (CS_0024_003C_003E8__locals32.data.GKAMANAAHIJ != null && CS_0024_003C_003E8__locals32.data.GKAMANAAHIJ.Contains(CS_0024_003C_003E8__locals32.module))
		{
			CS_0024_003C_003E8__locals32.callback?.Invoke(obj: true);
			return;
		}
		CS_0024_003C_003E8__locals32.overrideController = EKEFOMHDHNM(CS_0024_003C_003E8__locals32.animator, CS_0024_003C_003E8__locals32.data);
		BattleAnimatorConfig aKFBPHIKGDJ = CS_0024_003C_003E8__locals32.data.AKFBPHIKGDJ;
		if (aKFBPHIKGDJ == null)
		{
			COPEIPEIMCL(CS_0024_003C_003E8__locals32.data, (bool success) =>
			{
				if (CS_0024_003C_003E8__locals32.data.KIFMLOPBLHI || !CS_0024_003C_003E8__locals32._003C_003E4__this.OFFMKMBNDMP)
				{
					CS_0024_003C_003E8__locals32.callback?.Invoke(obj: false);
				}
				else if (!success)
				{
					NKPCJIMOOLG.HCACLDKOOCC("BattleAnimatorManager: Load config failed for " + CS_0024_003C_003E8__locals32.animator.name);
					CS_0024_003C_003E8__locals32.callback?.Invoke(obj: false);
				}
				else
				{
					CS_0024_003C_003E8__locals32._003C_003E4__this.HAINCEDOIHH(CS_0024_003C_003E8__locals32.data, CS_0024_003C_003E8__locals32.overrideController, CS_0024_003C_003E8__locals32.data.AKFBPHIKGDJ, CS_0024_003C_003E8__locals32.module, CS_0024_003C_003E8__locals32.callback);
				}
			});
		}
		else
		{
			HAINCEDOIHH(CS_0024_003C_003E8__locals32.data, CS_0024_003C_003E8__locals32.overrideController, aKFBPHIKGDJ, CS_0024_003C_003E8__locals32.module, CS_0024_003C_003E8__locals32.callback);
		}
	}

	private void FJONLFGJNDL(Animator JODIKCJCEIP, FDPBLINIGCB DMLAAAJAFLL)
	{
		DMLAAAJAFLL.KIFMLOPBLHI = true;
		if (DMLAAAJAFLL.NFPCMKIMOLO != null)
		{
			DMLAAAJAFLL.NFPCMKIMOLO.GetOverrides(HHCOIDBDJDE);
			if (DMLAAAJAFLL.AKFBPHIKGDJ != null)
			{
				foreach (BCCDPFLHLLJ item in DMLAAAJAFLL.GKAMANAAHIJ)
				{
					if (!DMLAAAJAFLL.AKFBPHIKGDJ.ModuleToClipConfig.TryGetValue(item, out var value))
					{
						continue;
					}
					foreach (KeyValuePair<string, string> item2 in value.ClipNameToRealClipPath)
					{
						BIDAOKJLHHC.FHMKCEGMDNI(HHCOIDBDJDE.GGMBBFPLMHH(item2.Key), DMLAAAJAFLL.AKFBPHIKGDJ.EFDMGNHFLEP(item2.Value));
					}
				}
			}
			if (JODIKCJCEIP != null && JODIKCJCEIP.runtimeAnimatorController == DMLAAAJAFLL.NFPCMKIMOLO)
			{
				JODIKCJCEIP.runtimeAnimatorController = DMLAAAJAFLL.JPEAHEAAOLF;
			}
			UnityEngine.Object.Destroy(DMLAAAJAFLL.NFPCMKIMOLO);
			DMLAAAJAFLL.NFPCMKIMOLO = null;
		}
		DMLAAAJAFLL.GKAMANAAHIJ.Clear();
		if (FIDACIGPOEF)
		{
			LoggerHelper.Error($"BattleAnimatorManager: RemoveAnimator {JODIKCJCEIP}");
		}
	}

	public void Release()
	{
		if (BDCLHCGJKNF == null)
		{
			return;
		}
		if (FIDACIGPOEF)
		{
			LoggerHelper.Error("BattleAnimatorManager: Release");
		}
		foreach (KeyValuePair<Animator, FDPBLINIGCB> item in BAKEADIDKHH)
		{
			FDPBLINIGCB value = item.Value;
			FJONLFGJNDL(item.Key, value);
			if (value.GKHJNGMKJJD)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(value.JPEAHEAAOLF);
			}
		}
		BAKEADIDKHH.Clear();
		BIDAOKJLHHC.NIJCKENBIHJ();
		OFFMKMBNDMP = false;
		BAKEADIDKHH = null;
		HHCOIDBDJDE = null;
		BIDAOKJLHHC = null;
		BDCLHCGJKNF = null;
	}

	private bool OFDDFKELAKF(FDPBLINIGCB DMLAAAJAFLL, AnimatorOverrideController LBDKKCNBCDK, BattleAnimatorConfig OHOBGIGFMNL, BCCDPFLHLLJ CDELEFFMPDL)
	{
		if (!OHOBGIGFMNL.ModuleToClipConfig.TryGetValue(CDELEFFMPDL, out var value))
		{
			return false;
		}
		LBDKKCNBCDK.GetOverrides(HHCOIDBDJDE);
		bool flag = true;
		Dictionary<string, AnimationClip> dictionary = new Dictionary<string, AnimationClip>();
		foreach (KeyValuePair<string, string> item in value.ClipNameToRealClipPath)
		{
			string text = OHOBGIGFMNL.EFDMGNHFLEP(item.Value);
			AnimationClip animationClip = BIDAOKJLHHC.ADBKIGENJJD(text);
			if (animationClip == null)
			{
				NKPCJIMOOLG.HCACLDKOOCC("BattleAnimatorManager: Load clip failed: " + text);
				flag = false;
				continue;
			}
			if (FIDACIGPOEF)
			{
				LoggerHelper.Error($"BattleAnimatorManager: Apply clip controller:{DMLAAAJAFLL.JPEAHEAAOLF.name} module:{CDELEFFMPDL} clip:{animationClip.name}");
			}
			dictionary.set_Item(item.Key, animationClip);
			HHCOIDBDJDE.HPBNKJPDKIC(item.Key, animationClip);
		}
		if (flag)
		{
			LBDKKCNBCDK.ApplyOverrides(HHCOIDBDJDE);
			BPJLNBEGHMP(DMLAAAJAFLL, CDELEFFMPDL);
		}
		if (!flag)
		{
			foreach (KeyValuePair<string, AnimationClip> item2 in dictionary)
			{
				BIDAOKJLHHC.FHMKCEGMDNI(item2.Value, OHOBGIGFMNL.EFDMGNHFLEP(value.ClipNameToRealClipPath.get_Item(item2.Key)));
			}
		}
		return flag;
	}

	private void BPJLNBEGHMP(FDPBLINIGCB DMLAAAJAFLL, BCCDPFLHLLJ CDELEFFMPDL)
	{
		if (FIDACIGPOEF)
		{
			LoggerHelper.Error($"BattleAnimatorManager: Restore module controller:{DMLAAAJAFLL.JPEAHEAAOLF.name} module:{CDELEFFMPDL}");
		}
		if (DMLAAAJAFLL.GKAMANAAHIJ == null)
		{
			DMLAAAJAFLL.GKAMANAAHIJ = new HashSet<BCCDPFLHLLJ>();
		}
		DMLAAAJAFLL.GKAMANAAHIJ.Add(CDELEFFMPDL);
	}

	public void CPKHPMEOIKN()
	{
		if (OFFMKMBNDMP)
		{
			if (FIDACIGPOEF)
			{
				LoggerHelper.Error("BattleAnimatorManager: UnloadUnusedClips");
			}
			if (BIDAOKJLHHC.MKINIKADEOM())
			{
				JABJKDMKGCL = 1f;
			}
		}
	}

	private AnimatorOverrideController EKEFOMHDHNM(Animator JODIKCJCEIP, FDPBLINIGCB DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.NFPCMKIMOLO == null)
		{
			DMLAAAJAFLL.NFPCMKIMOLO = new AnimatorOverrideController(DMLAAAJAFLL.JPEAHEAAOLF);
			JODIKCJCEIP.runtimeAnimatorController = DMLAAAJAFLL.NFPCMKIMOLO;
		}
		return DMLAAAJAFLL.NFPCMKIMOLO;
	}

	public ANMEIBEEJDC(bool JNFINIOCLBP, bool KGFKKLBNIMH, bool BJJFDDDKEHA)
	{
		OFFMKMBNDMP = JNFINIOCLBP;
		FIDACIGPOEF = KGFKKLBNIMH;
		KBOFGMJBCIM = BJJFDDDKEHA;
	}

	public void HFLNINNCPIK(Animator JODIKCJCEIP)
	{
		if (BAKEADIDKHH != null && (object)JODIKCJCEIP != null && BAKEADIDKHH.TryGetValue(JODIKCJCEIP, out var value))
		{
			FJONLFGJNDL(JODIKCJCEIP, value);
			BAKEADIDKHH.Remove(JODIKCJCEIP);
			BIDAOKJLHHC.MKINIKADEOM();
		}
	}

	public void Update()
	{
		if (JABJKDMKGCL > 0f)
		{
			JABJKDMKGCL -= Time.deltaTime;
			if (JABJKDMKGCL <= 0f)
			{
				Resources.UnloadUnusedAssets();
			}
		}
	}

	public bool GNGFEBDBAMJ(Animator JODIKCJCEIP, BCCDPFLHLLJ CDELEFFMPDL)
	{
		if (!OFFMKMBNDMP)
		{
			return false;
		}
		if (JODIKCJCEIP == null || !BAKEADIDKHH.TryGetValue(JODIKCJCEIP, out var value))
		{
			return false;
		}
		return value.GKAMANAAHIJ?.Contains(CDELEFFMPDL) ?? false;
	}

	public void AHDDONHNGMP(Animator JODIKCJCEIP, string KHEMPGKIBFP, bool INAIKEAGFEP = true)
	{
		if (!OFFMKMBNDMP || JODIKCJCEIP == null || string.IsNullOrEmpty(KHEMPGKIBFP) || BAKEADIDKHH.ContainsKey(JODIKCJCEIP))
		{
			return;
		}
		if (FIDACIGPOEF)
		{
			LoggerHelper.Error("BattleAnimatorManager: AddAnimator " + JODIKCJCEIP.gameObject.name + " controllerPath:" + KHEMPGKIBFP);
		}
		BAKEADIDKHH.Add(JODIKCJCEIP, new FDPBLINIGCB
		{
			KBILGOKHGNM = ONCKPOJFLBB.DMODHDJHJPJ(KHEMPGKIBFP),
			JPEAHEAAOLF = JODIKCJCEIP.runtimeAnimatorController,
			GKHJNGMKJJD = INAIKEAGFEP
		});
		foreach (BCCDPFLHLLJ item in HPJIKDCJDFO)
		{
			KCCFLHAEGFG(JODIKCJCEIP, item);
		}
	}

	private BattleAnimatorConfig INPCDELNIBI(FDPBLINIGCB DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.AKFBPHIKGDJ != null)
		{
			return DMLAAAJAFLL.AKFBPHIKGDJ;
		}
		try
		{
			string kBILGOKHGNM = DMLAAAJAFLL.KBILGOKHGNM;
			TextAsset textAsset = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<TextAsset>(kBILGOKHGNM);
			if (textAsset == null)
			{
				NKPCJIMOOLG.HCACLDKOOCC("BattleAnimatorManager: Load config failed: " + kBILGOKHGNM);
				return null;
			}
			DMLAAAJAFLL.AKFBPHIKGDJ = JsonConvert.DeserializeObject<BattleAnimatorConfig>(textAsset.text);
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
			return DMLAAAJAFLL.AKFBPHIKGDJ;
		}
		catch (Exception ex)
		{
			NKPCJIMOOLG.HCACLDKOOCC("BattleAnimatorManager: Load config exception: " + ex.Message);
			return null;
		}
	}

	private void COPEIPEIMCL(FDPBLINIGCB DMLAAAJAFLL, Action<bool> JJKNCOLEFOO)
	{
		PLIMDFKCKAO CS_0024_003C_003E8__locals10 = new PLIMDFKCKAO();
		CS_0024_003C_003E8__locals10.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals10.data = DMLAAAJAFLL;
		CS_0024_003C_003E8__locals10.configPath = CS_0024_003C_003E8__locals10.data.KBILGOKHGNM;
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<TextAsset>(CS_0024_003C_003E8__locals10.configPath, (string path, UnityEngine.Object asset, object userData) =>
		{
			TextAsset textAsset = asset as TextAsset;
			if (textAsset == null)
			{
				NKPCJIMOOLG.HCACLDKOOCC("BattleAnimatorManager: Load config failed: " + CS_0024_003C_003E8__locals10.configPath);
				CS_0024_003C_003E8__locals10.callback?.Invoke(obj: false);
				return;
			}
			try
			{
				CS_0024_003C_003E8__locals10.data.AKFBPHIKGDJ = JsonConvert.DeserializeObject<BattleAnimatorConfig>(textAsset.text);
				CS_0024_003C_003E8__locals10.callback?.Invoke(obj: true);
			}
			catch (Exception ex)
			{
				NKPCJIMOOLG.HCACLDKOOCC("BattleAnimatorManager: Deserialize config failed: " + ex.Message);
				CS_0024_003C_003E8__locals10.callback?.Invoke(obj: false);
			}
			finally
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
			}
		});
	}

	private void HAINCEDOIHH(FDPBLINIGCB DMLAAAJAFLL, AnimatorOverrideController LBDKKCNBCDK, BattleAnimatorConfig OHOBGIGFMNL, BCCDPFLHLLJ CDELEFFMPDL, Action<bool> JJKNCOLEFOO)
	{
		MHBKHJFINJI mHBKHJFINJI = new MHBKHJFINJI();
		mHBKHJFINJI.data = DMLAAAJAFLL;
		mHBKHJFINJI._003C_003E4__this = this;
		mHBKHJFINJI.config = OHOBGIGFMNL;
		mHBKHJFINJI.callback = JJKNCOLEFOO;
		mHBKHJFINJI.module = CDELEFFMPDL;
		mHBKHJFINJI.overrideController = LBDKKCNBCDK;
		if (!mHBKHJFINJI.config.ModuleToClipConfig.TryGetValue(mHBKHJFINJI.module, out mHBKHJFINJI.clipConfig))
		{
			mHBKHJFINJI.callback?.Invoke(obj: false);
			return;
		}
		mHBKHJFINJI.totalClips = mHBKHJFINJI.clipConfig.ClipNameToRealClipPath.Count;
		mHBKHJFINJI.loadedCount = 0;
		mHBKHJFINJI.loadedClips = new Dictionary<string, AnimationClip>();
		mHBKHJFINJI.pool = BIDAOKJLHHC;
		if (mHBKHJFINJI.totalClips == 0)
		{
			bool flag = !mHBKHJFINJI.data.KIFMLOPBLHI && OFFMKMBNDMP;
			if (flag)
			{
				BPJLNBEGHMP(mHBKHJFINJI.data, mHBKHJFINJI.module);
			}
			mHBKHJFINJI.callback?.Invoke(flag);
			return;
		}
		foreach (KeyValuePair<string, string> item in mHBKHJFINJI.clipConfig.ClipNameToRealClipPath)
		{
			DPJBANKMNCI CS_0024_003C_003E8__locals40 = new DPJBANKMNCI();
			CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1 = mHBKHJFINJI;
			CS_0024_003C_003E8__locals40.clipName = item.Key;
			string lIDCGLCPCMA = CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.config.EFDMGNHFLEP(item.Value);
			BIDAOKJLHHC.PEKJGBOBMGI(lIDCGLCPCMA, (string loadedPath, AnimationClip clip) =>
			{
				if (CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.data.KIFMLOPBLHI || !CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1._003C_003E4__this.OFFMKMBNDMP)
				{
					if (clip != null)
					{
						CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.pool.FHMKCEGMDNI(clip, loadedPath);
					}
					int num = CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.loadedCount;
					CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.loadedCount = num + 1;
					if (CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.loadedCount >= CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.totalClips)
					{
						foreach (KeyValuePair<string, AnimationClip> item2 in CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.loadedClips)
						{
							CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.pool.FHMKCEGMDNI(item2.Value, CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.config.EFDMGNHFLEP(CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.clipConfig.ClipNameToRealClipPath.get_Item(item2.Key)));
						}
						CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.loadedClips.Clear();
						CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.pool.MKINIKADEOM();
						CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.callback?.Invoke(obj: false);
					}
				}
				else
				{
					if (clip == null)
					{
						NKPCJIMOOLG.HCACLDKOOCC("BattleAnimatorManager: Load clip failed: " + loadedPath);
					}
					else
					{
						CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.loadedClips.set_Item(CS_0024_003C_003E8__locals40.clipName, clip);
					}
					int num = CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.loadedCount;
					CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.loadedCount = num + 1;
					if (CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.loadedCount >= CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.totalClips)
					{
						if (CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.loadedClips.Count != CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.totalClips || CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.data.GKAMANAAHIJ.Contains(CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.module))
						{
							foreach (KeyValuePair<string, AnimationClip> item3 in CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.loadedClips)
							{
								CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.pool.FHMKCEGMDNI(item3.Value, CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.config.EFDMGNHFLEP(CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.clipConfig.ClipNameToRealClipPath.get_Item(item3.Key)));
							}
							CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.callback?.Invoke(CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.data.GKAMANAAHIJ.Contains(CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.module));
						}
						else
						{
							CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1._003C_003E4__this.KHFJLJKGIIM(CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.overrideController, CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.loadedClips, CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.data, CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.module, CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1.callback);
						}
					}
				}
			});
		}
	}

	public void KCCFLHAEGFG(Animator JODIKCJCEIP, BCCDPFLHLLJ CDELEFFMPDL)
	{
		if (OFFMKMBNDMP && BMBGEADDJBC(JODIKCJCEIP, out var DMLAAAJAFLL) && (DMLAAAJAFLL.GKAMANAAHIJ == null || !DMLAAAJAFLL.GKAMANAAHIJ.Contains(CDELEFFMPDL)))
		{
			if (FIDACIGPOEF)
			{
				LoggerHelper.Error($"BattleAnimatorManager: Restore controller:{JODIKCJCEIP.name} module:{CDELEFFMPDL}");
			}
			AnimatorOverrideController lBDKKCNBCDK = EKEFOMHDHNM(JODIKCJCEIP, DMLAAAJAFLL);
			BattleAnimatorConfig battleAnimatorConfig = INPCDELNIBI(DMLAAAJAFLL);
			if (battleAnimatorConfig == null)
			{
				NKPCJIMOOLG.HCACLDKOOCC("BattleAnimatorManager: Get config failed for " + JODIKCJCEIP.name);
			}
			else if (!OFDDFKELAKF(DMLAAAJAFLL, lBDKKCNBCDK, battleAnimatorConfig, CDELEFFMPDL))
			{
				NKPCJIMOOLG.NHADPLDNKPF($"BattleAnimatorManager: Module {CDELEFFMPDL} not found in config");
			}
		}
	}
}
