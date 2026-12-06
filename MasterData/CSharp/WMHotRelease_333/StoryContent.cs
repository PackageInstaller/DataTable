using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class StoryContent
{
	public enum FadeType
	{
		None,
		Fadein,
		Fadeout
	}

	public class TalkerMoveInfo
	{
		public RoleMoveTo moveTo;

		public float duration;

		public FadeType fadeType;

		public TalkerMoveInfo()
		{
			moveTo = RoleMoveTo.None;
			duration = 0f;
			fadeType = FadeType.None;
		}

		public TalkerMoveInfo(RoleMoveTo moveTo, float duration, FadeType fadeType)
		{
			this.moveTo = moveTo;
			this.duration = duration;
			this.fadeType = fadeType;
		}
	}

	public class TalkerOffsetInfo
	{
		public Vector2 offset;

		public float duration;

		public FadeType fadeType;

		public TalkerOffsetInfo()
		{
			offset = Vector2.zero;
			duration = 0f;
			fadeType = FadeType.None;
		}

		public TalkerOffsetInfo(Vector2 offset, float duration, FadeType fadeType)
		{
			this.offset = offset;
			this.duration = duration;
			this.fadeType = fadeType;
		}
	}

	public enum ContentType
	{
		None = -1,
		Normal,
		Branch,
		Item,
		Move,
		TextAside,
		TypeWriter1,
		Video,
		TypeWriter2,
		TextCenter
	}

	public enum RoleMoveTo
	{
		None,
		Left,
		Middle,
		Right
	}

	public enum TalkerConfigType
	{
		None,
		Fadein,
		Fadeout,
		BottomToUpFadein,
		HorizontalShake,
		FadeinFromLeft,
		FadeinFromRight,
		FadeoutToLeft,
		FadeoutToRight,
		FarawayToLeft,
		FarawayToRight,
		MoveToLeft,
		MoveToLeftFadeout,
		MoveToCenter,
		MoveToCenterFadeout,
		MoveToRight,
		MoveToRightFadeout,
		RedDie,
		BlueDie,
		Impluse,
		Shake
	}

	public enum BGMFadeOutType
	{
		None = -1,
		Last,
		First,
		WithBG
	}

	public const float talkerMoveDuration = 0.5f;

	private static Vector2 LEFT_OFFSET = new Vector2(-100f, 0f);

	private static Vector2 RIGHT_OFFSET = new Vector2(100f, 0f);

	private static Vector2 BOTTOM_OFFSET = new Vector2(0f, -100f);

	private static Vector2 LEFT_OFFSET_LARGE = new Vector2(-1300f, 0f);

	private static Vector2 RIGHT_OFFSET_LARGE = new Vector2(1300f, 0f);

	public string scriptId;

	public string sortId;

	public string nextId;

	public ContentType type;

	public string name;

	public int[] talkerPos = Array.Empty<int>();

	public string[] talkerImage = Array.Empty<string>();

	public int[] lightness = Array.Empty<int>();

	public bool talkerNeedFadein;

	public float maxFadeinDuration;

	public float maxFadeoutDuration;

	public bool[] fadein = new bool[3];

	public float[] fadeinDuration = new float[3] { 1f, 1f, 1f };

	public TalkerMoveInfo[] talkerMoveTo = new TalkerMoveInfo[3]
	{
		new TalkerMoveInfo(),
		new TalkerMoveInfo(),
		new TalkerMoveInfo()
	};

	public TalkerOffsetInfo[] talkerInOffsetInfo = new TalkerOffsetInfo[3]
	{
		new TalkerOffsetInfo(),
		new TalkerOffsetInfo(),
		new TalkerOffsetInfo()
	};

	public TalkerOffsetInfo[] talkerOutOffsetInfo = new TalkerOffsetInfo[3]
	{
		new TalkerOffsetInfo(),
		new TalkerOffsetInfo(),
		new TalkerOffsetInfo()
	};

	public bool[] shake = new bool[3];

	public bool[] hShake = new bool[3];

	public bool[] fadeout = new bool[3];

	public float[] fadeoutDuration = new float[3] { 1f, 1f, 1f };

	public string content;

	public bool isNotTalk;

	public string bgImage;

	public string bgSex;

	public string bgMusic;

	public string bgAction;

	public BGMFadeOutType bGMFadeOutType;

	public string bgmOutTime;

	public string contentAudio;

	public string effectAudio;

	public string effectAudioB;

	public string effectAudioC;

	public string seActionB;

	public string seActionC;

	public string seAction;

	public bool effectAudioLoop;

	public ShakeAndFlashType shakeType;

	public string transferIn;

	public string transferInParam;

	public string transferOut;

	public string transferOutParam;

	public Dictionary<int, ImpluseForRole.ImpulseType> impluse = new Dictionary<int, ImpluseForRole.ImpulseType>();

	public DissoveType[] roleDie = new DissoveType[3];

	public string bgEffectName;

	public List<string> bgEffectLayer;

	public string bgEffectPath;

	public PaletteType paletteType;

	public bool halfMask;

	public Vector2 bgSize;

	public bool bgMove;

	public Vector2 bgPosBeforeMove;

	public Vector2 bgPosAfterMove;

	public float bgMoveDuration;

	public bool bgScale;

	public float bgScaleOrigin = 1f;

	public float bgScaleEnd = 1f;

	public float bgScaleDuration;

	public Ease bgEase = Ease.Linear;

	public string itemId;

	public List<string> branchContentArr = new List<string>();

	public List<string> branchNextIdArr = new List<string>();

	public string branchJumpId;

	public bool isAutoWait;

	public string autoWaitTime;

	public bool autoWaitNotJump;

	public bool IsHead;

	public string[] HeadSetting = new string[2]
	{
		string.Empty,
		string.Empty
	};

	public bool IsHeadEffects;

	public float duration;

	public float delayForShowTalk;

	public string videoName = string.Empty;

	public StoryContent(IReadOnlyDictionary<string, string> info)
	{
		scriptId = info.get_Item("script_id");
		sortId = info.get_Item("sort_id");
		string[] array = info.get_Item("type").Split(';');
		if (array.Length == 2)
		{
			duration = float.Parse(array[1]);
		}
		type = (ContentType)int.Parse(array[0]);
		name = info.get_Item("name");
		if (info.get_Item("talker") != "0" && !string.IsNullOrEmpty(info.get_Item("talker")))
		{
			string[] array2 = info.get_Item("talker").Split(';');
			talkerImage = array2;
			string[] array3 = info.get_Item("talker_pos").Split(';');
			string[] array4 = info.get_Item("lightness").Split(';');
			talkerPos = new int[array3.Length];
			lightness = new int[array4.Length];
			if (array3.Length != array4.Length)
			{
				Debug.LogError("剧情配置表错误，立绘的位置和亮度数量不一致，script_id：" + scriptId + ",sort_id:" + sortId);
			}
			for (int i = 0; i < array3.Length; i++)
			{
				try
				{
					talkerPos[i] = int.Parse(array3[i]);
					lightness[i] = int.Parse(array4[i]);
				}
				catch
				{
					Debug.LogError("剧情配置错误，scriptId：" + scriptId + ",sortId:" + sortId + ", talkerPos 和 lightness " + array3[i] + "_" + array4[i]);
					talkerPos[i] = 0;
					lightness[i] = 0;
				}
			}
		}
		string text = info.get_Item("content");
		string empty = string.Empty;
		empty = text;
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicSpecialWordsConfig = LogicCache.DicSpecialWordsConfig;
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in dicSpecialWordsConfig)
		{
			string text2 = item.Value.get_Item("before");
			string newValue = item.Value.get_Item("after");
			if (text.IndexOf(text2) != -1)
			{
				empty = text.Replace(text2, newValue);
			}
		}
		content = empty;
		isNotTalk = info.get_Item("is_not_talk") == "1";
		string[] array5 = info.get_Item("effect_audio").Split(';');
		effectAudio = array5[0];
		if (array5.Length > 1)
		{
			effectAudioLoop = array5[1] == "1";
		}
		effectAudioB = info.get_Item("effect_audioB");
		effectAudioC = info.get_Item("effect_audioC");
		seActionB = info.get_Item("se_actionB");
		seActionC = info.get_Item("se_actionC");
		seAction = info.get_Item("se_action");
		contentAudio = info.get_Item("content_audio");
		shakeType = ((!(info.get_Item("shake") == string.Empty)) ? ((ShakeAndFlashType)int.Parse(info.get_Item("shake"))) : ShakeAndFlashType.None);
		nextId = info.get_Item("next_id");
		transferIn = ((!string.IsNullOrEmpty(info.get_Item("transfer_in"))) ? info.get_Item("transfer_in") : "0");
		transferInParam = ((!string.IsNullOrEmpty(info.get_Item("transfer_in_param"))) ? info.get_Item("transfer_in_param") : "1");
		transferOut = ((!string.IsNullOrEmpty(info.get_Item("transfer_out"))) ? info.get_Item("transfer_out") : "0");
		transferOutParam = ((!string.IsNullOrEmpty(info.get_Item("transfer_out_param"))) ? info.get_Item("transfer_out_param") : "1");
		itemId = info.get_Item("item_id");
		if (!string.IsNullOrEmpty(info.get_Item("branch")))
		{
			string[] array6 = info.get_Item("branch").Split(';');
			for (int j = 0; j < array6.Length; j++)
			{
				string[] array7 = array6[j].Split('#');
				branchContentArr.Add(array7[0]);
				branchNextIdArr.Add(array7[1]);
			}
		}
		branchJumpId = info.get_Item("branch_jump");
		halfMask = info.get_Item("half_mask") == "1";
		paletteType = ((!string.IsNullOrEmpty(info.get_Item("palette"))) ? ((PaletteType)int.Parse(info.get_Item("palette"))) : PaletteType.None);
		if (!string.IsNullOrEmpty(info.get_Item("auto_continue")))
		{
			string[] array8 = info.get_Item("auto_continue").Split(';');
			autoWaitTime = array8[0];
			isAutoWait = true;
			if (array8.Length > 1)
			{
				autoWaitNotJump = true;
			}
		}
		else
		{
			autoWaitTime = string.Empty;
			isAutoWait = false;
		}
		ParseHeadSetting(info);
		ParseBgParam(info);
		ParseTalkerConfig(info.get_Item("left"), 0);
		ParseTalkerConfig(info.get_Item("right"), 1);
		ParseTalkerConfig(info.get_Item("middle"), 2);
		ParseVideo(info);
	}

	private void ParseHeadSetting(IReadOnlyDictionary<string, string> info)
	{
		string value = info.get_Item("headSetting");
		IsHeadEffects = info.get_Item("isEffects") == "1";
		if (string.IsNullOrEmpty(value))
		{
			IsHead = false;
			return;
		}
		IsHead = true;
		HeadSetting = info.get_Item("headSetting").Split(';');
	}

	private void ParseTalkerConfig(string config, int index)
	{
		if (string.IsNullOrEmpty(config))
		{
			return;
		}
		string[] array = config.Split('#');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(';');
			TalkerConfigType talkerConfigType = (TalkerConfigType)int.Parse(array2[0]);
			string text = ((array2.Length <= 1) ? string.Empty : array2[1]);
			switch (talkerConfigType)
			{
			case TalkerConfigType.Fadein:
				ParseTalkerFade(text, index, isFadein: true);
				break;
			case TalkerConfigType.Fadeout:
				ParseTalkerFade(text, index, isFadein: false);
				break;
			case TalkerConfigType.Shake:
				shake[index] = true;
				break;
			case TalkerConfigType.HorizontalShake:
				hShake[index] = true;
				break;
			case TalkerConfigType.RedDie:
				roleDie[index] = DissoveType.red;
				break;
			case TalkerConfigType.BlueDie:
				roleDie[index] = DissoveType.blue;
				break;
			case TalkerConfigType.Impluse:
				impluse.Add(index, (ImpluseForRole.ImpulseType)int.Parse(text));
				break;
			case TalkerConfigType.MoveToLeft:
				ParseTalkerMoveTo(text, index, RoleMoveTo.Left, FadeType.None);
				break;
			case TalkerConfigType.MoveToCenter:
				ParseTalkerMoveTo(text, index, RoleMoveTo.Middle, FadeType.None);
				break;
			case TalkerConfigType.MoveToRight:
				ParseTalkerMoveTo(text, index, RoleMoveTo.Right, FadeType.None);
				break;
			case TalkerConfigType.MoveToLeftFadeout:
				ParseTalkerMoveTo(text, index, RoleMoveTo.Left, FadeType.Fadeout);
				break;
			case TalkerConfigType.MoveToCenterFadeout:
				ParseTalkerMoveTo(text, index, RoleMoveTo.Middle, FadeType.Fadeout);
				break;
			case TalkerConfigType.MoveToRightFadeout:
				ParseTalkerMoveTo(text, index, RoleMoveTo.Right, FadeType.Fadeout);
				break;
			case TalkerConfigType.BottomToUpFadein:
				ParseTalkerInOffset(text, index, BOTTOM_OFFSET, FadeType.Fadein);
				break;
			case TalkerConfigType.FadeinFromLeft:
				ParseTalkerInOffset(text, index, LEFT_OFFSET, FadeType.Fadein);
				break;
			case TalkerConfigType.FadeinFromRight:
				ParseTalkerInOffset(text, index, RIGHT_OFFSET, FadeType.Fadein);
				break;
			case TalkerConfigType.FadeoutToLeft:
				ParseTalkerOutOffset(text, index, LEFT_OFFSET, FadeType.Fadeout);
				break;
			case TalkerConfigType.FadeoutToRight:
				ParseTalkerOutOffset(text, index, RIGHT_OFFSET, FadeType.Fadeout);
				break;
			case TalkerConfigType.FarawayToLeft:
				ParseTalkerOutOffset(text, index, LEFT_OFFSET_LARGE, FadeType.Fadeout);
				break;
			case TalkerConfigType.FarawayToRight:
				ParseTalkerOutOffset(text, index, RIGHT_OFFSET_LARGE, FadeType.Fadeout);
				break;
			}
		}
	}

	private void ParseTalkerMoveTo(string durationStr, int index, RoleMoveTo moveTo, FadeType fadeType)
	{
		float a = float.Parse(durationStr);
		maxFadeinDuration = Mathf.Max(a, maxFadeinDuration);
		talkerMoveTo[index] = new TalkerMoveInfo(moveTo, a, fadeType);
	}

	private void ParseTalkerInOffset(string durationStr, int index, Vector2 offset, FadeType fadeType)
	{
		float num = float.Parse(durationStr);
		talkerInOffsetInfo[index] = new TalkerOffsetInfo(offset, num, fadeType);
	}

	private void ParseTalkerOutOffset(string durationStr, int index, Vector2 offset, FadeType fadeType)
	{
		float num = float.Parse(durationStr);
		talkerOutOffsetInfo[index] = new TalkerOffsetInfo(offset, num, fadeType);
	}

	private void ParseTalkerFade(string str, int index, bool isFadein)
	{
		if (!string.IsNullOrEmpty(str) && !(str == "0"))
		{
			if (isFadein)
			{
				fadein[index] = true;
				fadeinDuration[index] = float.Parse(str);
			}
			else
			{
				fadeout[index] = true;
				fadeoutDuration[index] = float.Parse(str);
			}
		}
	}

	private void ParseBgParam(IReadOnlyDictionary<string, string> info)
	{
		bgSex = info.get_Item("bg_sex");
		if (bgSex == "1")
		{
			PlayerModel model = LocalPlayer.inst.model;
			if (model.sex == 1)
			{
				bgImage = info.get_Item("bg") + "_f";
			}
			else
			{
				bgImage = info.get_Item("bg");
			}
		}
		else
		{
			bgImage = info.get_Item("bg");
		}
		bgMusic = info.get_Item("bg_music");
		bgAction = ((!info.ContainsKey("bg_action")) ? string.Empty : info.get_Item("bg_action").ToLower());
		if (string.IsNullOrEmpty(info.get_Item("bgm_out_type")))
		{
			bGMFadeOutType = BGMFadeOutType.None;
		}
		else
		{
			bGMFadeOutType = (BGMFadeOutType)int.Parse(info.get_Item("bgm_out_type"));
		}
		bgmOutTime = info.get_Item("bgm_out_time");
		if (string.IsNullOrEmpty(info.get_Item("bgm_out_time")))
		{
			bgmOutTime = "0";
		}
		string text = info.get_Item("bg_size");
		if (string.IsNullOrEmpty(text))
		{
			bgSize = new Vector2(2048f, 1024f);
		}
		else
		{
			string[] array = text.Split('*');
			bgSize = new Vector2(int.Parse(array[0]), int.Parse(array[1]));
		}
		if (string.IsNullOrEmpty(info.get_Item("bg_effect")) || info.get_Item("bg_effect") == "0")
		{
			bgEffectName = "0";
		}
		else
		{
			bgEffectName = info.get_Item("bg_effect");
			string[] array2 = bgEffectName.Split('*');
			bgEffectName = array2[0];
			if (array2.Length > 1)
			{
				bgEffectLayer = new List<string>();
				for (int i = 1; i < array2.Length; i++)
				{
					bgEffectLayer.Add(array2[i]);
				}
			}
		}
		string[] array3 = bgEffectName.Split(';');
		bgEffectName = array3[0];
		bgEffectPath = GetBgEffectPath(bgEffectName);
		if (array3.Length > 1)
		{
			delayForShowTalk = float.Parse(array3[1]);
		}
		string text2 = info.get_Item("bg_move");
		if (string.IsNullOrEmpty(text2))
		{
			bgMove = false;
		}
		else
		{
			string[] array4 = text2.Split(';');
			bgPosBeforeMove = new Vector2(float.Parse(array4[0]), float.Parse(array4[1]));
			bgPosAfterMove = new Vector2(float.Parse(array4[2]), float.Parse(array4[3]));
			bgMoveDuration = float.Parse(array4[4]);
			bgMove = bgPosBeforeMove != bgPosAfterMove;
		}
		string text3 = info.get_Item("bg_scale");
		if (string.IsNullOrEmpty(text3))
		{
			bgScale = false;
		}
		else
		{
			string[] array5 = text3.Split(';');
			bgScaleOrigin = float.Parse(array5[0]);
			bgScaleEnd = float.Parse(array5[1]);
			bgScaleDuration = float.Parse(array5[2]);
			bgScale = bgScaleOrigin != bgScaleEnd;
		}
		string text4 = info.get_Item("bg_speed");
		if (!string.IsNullOrEmpty(text4))
		{
			switch (text4)
			{
			case "0":
				bgEase = Ease.Linear;
				break;
			case "1":
				bgEase = Ease.OutCubic;
				break;
			case "2":
				bgEase = Ease.InCubic;
				break;
			default:
				bgEase = Ease.Linear;
				break;
			}
		}
	}

	private string GetBgEffectPath(string type)
	{
		if (type == "0")
		{
			return string.Empty;
		}
		return Define.UIEffectPath + type;
	}

	private void ParseVideo(IReadOnlyDictionary<string, string> info)
	{
		videoName = ((!info.ContainsKey("video")) ? string.Empty : info.get_Item("video"));
		if (videoName == "0")
		{
			videoName = string.Empty;
		}
		if (videoName != string.Empty && !videoName.EndsWith(".mp4"))
		{
			videoName += ".mp4";
		}
	}
}
