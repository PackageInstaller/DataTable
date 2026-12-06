using System;
using System.Collections.Generic;
using CommonFrameWork;
using Framework.Model;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace TimelineTools.MiscellaneousParts;

[RequireComponent(typeof(PlayableDirector))]
public class MiscellaneousPartsLoader : MonoBehaviour, ICMGGFJPHLD
{
	public enum LNCIAKGNMJF
	{
		None,
		Prefab,
		AnimationClip
	}

	[Serializable]
	public class PartEntry
	{
		[Tooltip("选择当前条目的资源类型，将根据类型显示对应的配置字段")]
		public LNCIAKGNMJF Type;

		[LIJKOFFMODK(typeof(GameObject))]
		[Tooltip("从 Project 窗口拖入预制体，自动提取资源路径。运行时仅使用路径，不持有资源引用")]
		public string PrefabPath;

		[Tooltip("模型实例化后挂载到哪个 Transform 下。\n为空则挂到组件所在节点下")]
		public Transform PrefabSlot;

		[Tooltip("实例化后，将预制体上的 Animator 绑定到指定名称的 AnimationTrack。\n若预制体上无 Animator 或找不到该轨道，则不执行操作。\n留空则不绑定")]
		public string BindTrackName;

		[Tooltip("标记此预制体为特效挂载目标。LoadMiscEffectClip 通过此标识查找对应的 ModelLgpBehaviour。\n留空表示不作为特效挂载目标")]
		public string EffectMountKey;

		[LIJKOFFMODK(typeof(AnimationClip))]
		[Tooltip("从 Project 窗口拖入 AnimationClip，自动提取资源路径。运行时仅使用路径，不持有资源引用")]
		public string AnimationPath;

		[Tooltip("目标 Timeline 动画轨道的名称。\n若留空则使用跳过")]
		public string TrackName;

		public PartEntry()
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

	[Serializable]
	public class PartConfig
	{
		[Tooltip("运行时通过 LoadPart(miscId) 调用的唯一标识符")]
		public int MiscId;

		[Tooltip("该 MiscId 下包含的所有资源条目，每个条目可以是预制体或动画片段。\n需要同时加载模型和动画时添加多条条目即可")]
		public List<PartEntry> Entries = new List<PartEntry>();
	}

	[Header("部件配置列表")]
	[SerializeField]
	private List<PartConfig> partConfigs = new List<PartConfig>();

	private int OAFPHICENAM;

	private readonly Dictionary<(int MiscId, string EffectMountKey), GameObject> LDNBFINKPII = new Dictionary<(int, string), GameObject>();

	private PlayableDirector PNHOJDIPEBI;

	private PlayableDirector OPOELKGCFDB
	{
		get
		{
			if (PNHOJDIPEBI == null)
			{
				PNHOJDIPEBI = GetComponent<PlayableDirector>();
			}
			return PNHOJDIPEBI;
		}
	}

	public bool MEPOIMACGMM(out int GBIBGBLNKHN)
	{
		if (partConfigs.Count > 0 && partConfigs.get_Item(0) != null)
		{
			GBIBGBLNKHN = partConfigs.get_Item(0).MiscId;
			return true;
		}
		GBIBGBLNKHN = 0;
		return false;
	}

	private bool ECIKLOLDFEN(int GBIBGBLNKHN, out PartConfig OHOBGIGFMNL)
	{
		foreach (PartConfig partConfig in partConfigs)
		{
			if (partConfig != null && partConfig.MiscId == GBIBGBLNKHN)
			{
				OHOBGIGFMNL = partConfig;
				return true;
			}
		}
		OHOBGIGFMNL = null;
		return false;
	}

	private void IEEABGLKEBP(GameObject PJIBLJBPEAO, string JANFKIIFBHG)
	{
		PlayableDirector playableDirector = OPOELKGCFDB;
		if (playableDirector == null)
		{
			return;
		}
		TimelineAsset timelineAsset = playableDirector.playableAsset as TimelineAsset;
		if (!(timelineAsset == null))
		{
			if (!ADALHCNMIBD(timelineAsset, JANFKIIFBHG, out var ELNHEKLHDIE))
			{
				NKPCJIMOOLG.NHADPLDNKPF("MiscellaneousPartsLoader.TryBindAnimator: 未找到轨道 '" + JANFKIIFBHG + "'，跳过绑定。");
				return;
			}
			Animator value = PJIBLJBPEAO.GGIKAPJFCNL<Animator>();
			playableDirector.SetGenericBinding(ELNHEKLHDIE, value);
		}
	}

	public ModelLgpBehaviour INGLLAGGOHP(int GBIBGBLNKHN, string FGPJBDBBMAK)
	{
		if (string.IsNullOrEmpty(FGPJBDBBMAK))
		{
			return null;
		}
		if (LDNBFINKPII.TryGetValue((GBIBGBLNKHN, FGPJBDBBMAK), out var value) && value != null)
		{
			return value.GetComponentInChildren<ModelLgpBehaviour>();
		}
		return null;
	}

	private AnimationClip FFDHLLBJDOM(string LJOKKHADJFE)
	{
		if (string.IsNullOrEmpty(LJOKKHADJFE))
		{
			NKPCJIMOOLG.HCACLDKOOCC("LoadAnimationClip: 路径为空。");
			return null;
		}
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>(LJOKKHADJFE);
	}

	private GameObject GBDJLCIMAHD(string LJOKKHADJFE, Transform NMMILDIJDLE)
	{
		if (string.IsNullOrEmpty(LJOKKHADJFE))
		{
			NKPCJIMOOLG.HCACLDKOOCC("InstantiateModel: 路径为空。");
			return null;
		}
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(LJOKKHADJFE);
		if (gameObject == null)
		{
			return null;
		}
		return UnityEngine.Object.Instantiate(gameObject, NMMILDIJDLE);
	}

	public bool JIDCKDNOFBM(int GBIBGBLNKHN)
	{
		PartConfig OHOBGIGFMNL;
		return ECIKLOLDFEN(GBIBGBLNKHN, out OHOBGIGFMNL);
	}

	public void JJGCEIJEIPI(int GBIBGBLNKHN)
	{
		if (!ECIKLOLDFEN(GBIBGBLNKHN, out var OHOBGIGFMNL))
		{
			NKPCJIMOOLG.HCACLDKOOCC($"MiscellaneousPartsLoader.LoadPart: 未找到 Id 为 '{GBIBGBLNKHN}' 的部件配置。");
			return;
		}
		if (GBIBGBLNKHN == OAFPHICENAM)
		{
			NKPCJIMOOLG.NHADPLDNKPF($"MiscellaneousPartsLoader.LoadPart: 忽略重复加载 Id 为 '{GBIBGBLNKHN}' 的部件。");
			return;
		}
		CKHCEDNLOKP(OHOBGIGFMNL.Entries, GBIBGBLNKHN);
		MEGFIBCEOCC(OHOBGIGFMNL.Entries);
		OAFPHICENAM = GBIBGBLNKHN;
		NKPCJIMOOLG.CKHGCCLDHFA($"MiscellaneousPartsLoader: 部件 '{GBIBGBLNKHN}' 加载完成。");
	}

	private void OJCIDLOAFEP(GameObject ACIJMPDCLOM)
	{
		LODCustomGroup componentInChildren = ACIJMPDCLOM.GetComponentInChildren<LODCustomGroup>();
		if (componentInChildren != null)
		{
			componentInChildren.MLMEEEDKBPA(DEGIKJNDPNE: true);
			if (GGGGICBGILK())
			{
				componentInChildren.FMIGCLBEFLP(1, BOGLNCMNGGG: false);
				componentInChildren.FOILKELLMPC(1, EEHMCOEDBDI: false, COCPLDFPOOD: true);
			}
			else
			{
				componentInChildren.FMIGCLBEFLP(0, BOGLNCMNGGG: true);
				componentInChildren.FOILKELLMPC(0, EEHMCOEDBDI: false, COCPLDFPOOD: true);
			}
		}
	}

	private void CKHCEDNLOKP(List<PartEntry> IINEHHIDJBB, int GBIBGBLNKHN)
	{
		bool flag = false;
		foreach (PartEntry item in IINEHHIDJBB)
		{
			if (item != null && item.Type == LNCIAKGNMJF.Prefab && !string.IsNullOrEmpty(item.PrefabPath))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		LDNBFINKPII.Clear();
		foreach (PartEntry item2 in IINEHHIDJBB)
		{
			if (item2 == null || item2.Type != LNCIAKGNMJF.Prefab || string.IsNullOrEmpty(item2.PrefabPath))
			{
				continue;
			}
			GameObject gameObject = GBDJLCIMAHD(item2.PrefabPath, item2.PrefabSlot);
			if (gameObject == null)
			{
				NKPCJIMOOLG.NHADPLDNKPF("MiscellaneousPartsLoader.LoadPart: 无法加载模型，路径 '" + item2.PrefabPath + "'。");
				continue;
			}
			gameObject.transform.MDCAEBBOIKK();
			OJCIDLOAFEP(gameObject);
			if (!string.IsNullOrEmpty(item2.EffectMountKey))
			{
				LDNBFINKPII.set_Item((GBIBGBLNKHN, item2.EffectMountKey), gameObject);
			}
			if (!string.IsNullOrEmpty(item2.BindTrackName))
			{
				IEEABGLKEBP(gameObject, item2.BindTrackName);
			}
		}
	}

	private void MEGFIBCEOCC(List<PartEntry> IINEHHIDJBB)
	{
		bool flag = false;
		foreach (PartEntry item in IINEHHIDJBB)
		{
			if (item != null && item.Type == LNCIAKGNMJF.AnimationClip && !string.IsNullOrEmpty(item.AnimationPath))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		PlayableDirector playableDirector = OPOELKGCFDB;
		if (playableDirector == null)
		{
			NKPCJIMOOLG.NHADPLDNKPF("MiscellaneousPartsLoader.LoadPart: 目标 GameObject 上没有 PlayableDirector，无法添加动画轨道。");
			return;
		}
		TimelineAsset timelineAsset = playableDirector.playableAsset as TimelineAsset;
		if (timelineAsset == null)
		{
			NKPCJIMOOLG.NHADPLDNKPF("MiscellaneousPartsLoader.LoadPart: PlayableDirector 的 playableAsset 不是 TimelineAsset。");
			return;
		}
		foreach (PartEntry item2 in IINEHHIDJBB)
		{
			if (item2 == null || item2.Type != LNCIAKGNMJF.AnimationClip || string.IsNullOrEmpty(item2.AnimationPath))
			{
				continue;
			}
			AnimationClip animationClip = FFDHLLBJDOM(item2.AnimationPath);
			if (animationClip == null)
			{
				NKPCJIMOOLG.NHADPLDNKPF("MiscellaneousPartsLoader.LoadPart: 动画片段加载失败，路径 '" + item2.AnimationPath + "'，跳过。");
				continue;
			}
			string trackName = item2.TrackName;
			if (!ADALHCNMIBD(timelineAsset, trackName, out var ELNHEKLHDIE))
			{
				NKPCJIMOOLG.NHADPLDNKPF("MiscellaneousPartsLoader.LoadPart: 未找到轨道 '" + trackName + "'，跳过。");
				continue;
			}
			bool flag2 = false;
			foreach (TimelineClip clip in ELNHEKLHDIE.GetClips())
			{
				if (clip.asset is AnimationPlayableAsset animationPlayableAsset)
				{
					flag2 = true;
					animationPlayableAsset.clip = animationClip;
				}
			}
			if (!flag2)
			{
				NKPCJIMOOLG.NHADPLDNKPF("MiscellaneousPartsLoader.LoadPart: 轨道 '" + trackName + "' 上没有 AnimationPlayableAsset 类型的剪辑，跳过。");
			}
		}
		playableDirector.RebuildGraph();
	}

	private bool GGGGICBGILK()
	{
		if (DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.LowLODMode))
		{
			return true;
		}
		if (IFONOONFFFM.NINHLFCPPEE && IFONOONFFFM.DHJHGPKPPKI())
		{
			return IFONOONFFFM.CEDDLMPJLJD();
		}
		return false;
	}

	private bool ADALHCNMIBD(TimelineAsset FMDMOPMBGMK, string JANFKIIFBHG, out AnimationTrack ELNHEKLHDIE)
	{
		ELNHEKLHDIE = null;
		if (FMDMOPMBGMK == null || string.IsNullOrEmpty(JANFKIIFBHG))
		{
			return false;
		}
		Stack<TrackAsset> stack = global::CBJBMMNFNCJ<Stack<TrackAsset>>.BPNNBLKPKGL();
		stack.Clear();
		foreach (TrackAsset rootTrack in FMDMOPMBGMK.GetRootTracks())
		{
			stack.Push(rootTrack);
		}
		while (stack.Count > 0)
		{
			TrackAsset trackAsset = stack.Pop();
			if (trackAsset is AnimationTrack animationTrack && trackAsset.name == JANFKIIFBHG)
			{
				ELNHEKLHDIE = animationTrack;
				stack.Clear();
				global::CBJBMMNFNCJ<Stack<TrackAsset>>.ReleaseGlobal(stack);
				return true;
			}
			foreach (TrackAsset childTrack in trackAsset.GetChildTracks())
			{
				stack.Push(childTrack);
			}
		}
		stack.Clear();
		global::CBJBMMNFNCJ<Stack<TrackAsset>>.ReleaseGlobal(stack);
		return false;
	}
}
