using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SkinInfo
{
	private const string SkinPosJsonPath = "Battle/other/SkinPos.json.txt";

	private static Dictionary<string, Dictionary<string, object>> skinPosJson;

	public string BattleHeadPath { get; protected set; }

	public string BattleSmallHeadPath { get; protected set; }

	public string PaintingNormal { get; protected set; }

	public string PaintingBasic { get; protected set; }

	public string PaintingGetFace { get; protected set; }

	public string PaintingFinallyDialogFace { get; protected set; }

	public string BattleModelPath { get; protected set; }

	public string InfrasModelPath { get; protected set; }

	public int InfrasAppendCardId { get; protected set; }

	public string BookHeadPath { get; protected set; }

	public string SpineNormal { get; protected set; }

	public Vector2 PaintingPosSY { get; protected set; }

	public Vector2 PaintingScaleSY { get; protected set; }

	public Vector2 SpinePosSY { get; protected set; }

	public Vector2 SpineScaleSY { get; protected set; }

	public Vector2 PaintingPosMP { get; protected set; }

	public Vector2 PaintingScaleMP { get; protected set; }

	public Vector2 PaintingPosYL { get; protected set; }

	public Vector2 PaintingScaleYL { get; protected set; }

	public Vector2 PaintingScaleXQY { get; protected set; }

	public Vector2 PaintingScaleBG { get; protected set; }

	public Vector2 SpineScaleBG { get; protected set; }

	public Vector2 PaintingPosKPF { get; protected set; }

	public Vector2 PaintingScaleKPF { get; protected set; }

	public Vector2 SpinePosKPF { get; protected set; }

	public Vector2 SpineScaleKPF { get; protected set; }

	public Vector2 PaintingPosSJ { get; protected set; }

	public Vector2 PaintingScaleSJ { get; protected set; }

	public float PaintingScaleMinSJ { get; protected set; }

	public float PaintingScaleMaxSJ { get; protected set; }

	public float PaintingScaleMinPf { get; protected set; }

	public float PaintingScaleMaxPf { get; protected set; }

	public Vector2 FinallyDialogPos { get; protected set; }

	public Vector2 FinallyDialogScale { get; protected set; }

	public Vector2 PaintingScaleXl { get; protected set; }

	public Vector2 PaintingPosCk { get; protected set; }

	public Vector2 PaintingScaleCk { get; protected set; }

	public Vector2 PaintingPosCkFG { get; protected set; }

	public Vector2 PaintingScaleCkFG { get; protected set; }

	public Vector2 PaintingEndCk { get; protected set; }

	public Vector2 TalkPosRight { get; protected set; }

	public Vector2 TalkScaleRight { get; protected set; }

	public Vector2 TalkPosLeft { get; protected set; }

	public Vector2 TalkScaleLeft { get; protected set; }

	public Vector2 TalkPosMiddle { get; protected set; }

	public Vector2 TalkScaleMiddle { get; protected set; }

	public Vector2 PaintingPosQh { get; protected set; }

	public Vector2 PaintingScaleQh { get; protected set; }

	public Vector2 PaintingPosXlQh { get; protected set; }

	public Vector2 PaintingScaleXlQh { get; protected set; }

	public Vector2 PaintingPosQn { get; protected set; }

	public Vector2 PaintingScaleQn { get; protected set; }

	public Vector2 PaintingScaleJn { get; protected set; }

	public Vector2 PaintingPosDa { get; protected set; }

	public Vector2 PaintingScaleDa { get; protected set; }

	public Vector2 PaintingPosPf { get; protected set; }

	public Vector2 PaintingScalePf { get; protected set; }

	public Vector2 PaintingPosPf2 { get; protected set; }

	public Vector2 PaintingScalePf2 { get; protected set; }

	public Vector2 SpinePosPf { get; protected set; }

	public Vector2 SpineScalePf { get; protected set; }

	public Vector2 SkinNamePos { get; protected set; }

	public Vector2 SkinNameScale { get; protected set; }

	public Vector2 SkinPosBack1 { get; protected set; }

	public Vector2 SkinScaleBack1 { get; protected set; }

	public Vector2 SkinPosBack2 { get; protected set; }

	public Vector2 SkinScaleBack2 { get; protected set; }

	public Vector2 PaintingBattlePosJl { get; protected set; }

	public Vector2 PaintingBattleScaleJl { get; protected set; }

	public Vector2 PaintingBattlePosXx { get; protected set; }

	public Vector2 PaintingBattleScaleXx { get; protected set; }

	public Vector2 ArmouredPosSy { get; protected set; }

	public Vector2 ArmouredScaleSy { get; protected set; }

	public Vector2 ArmouredSpinePosSy { get; protected set; }

	public Vector2 ArmouredSpineScaleSy { get; protected set; }

	public string ArmouredSpineNormal { get; protected set; }

	public string AidePictureName { get; protected set; }

	public string AidePictureExplain { get; protected set; }

	public string SkinAuthor { get; protected set; }

	public string SkinBackImage1 { get; protected set; }

	public string SkinBackImage2 { get; protected set; }

	public string SkinLogo { get; protected set; }

	public string SkinHead { get; protected set; }

	public string SkinNameImage { get; protected set; }

	public string SkinBasemap { get; protected set; }

	public int UnlockPhase { get; protected set; }

	public int IsUseAtPf { get; protected set; }

	public bool IsUseLv2D { get; protected set; }

	public bool IsUseArmouredLv2D { get; protected set; }

	public SkinInfo(string cardId, string skinId)
	{
		string key = cardId + "_" + skinId;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardSkinConfig.get_Item(key);
		PlayerModel model = LocalPlayer.inst.model;
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardCommanderConfig = LogicCache.DicCardCommanderConfig;
		BattleSmallHeadPath = GetDamagePreviewHeadPath(cardId, skinId);
		string text = LogicUtils.JoinString(cardId, skinId);
		PaintingBasic = "rwzjm-lh-" + text;
		PaintingGetFace = "ckhd_" + text;
		string text2 = LogicUtils.JoinString(cardId, skinId);
		if (model.sex == 1 && dicCardCommanderConfig.ContainsKey(int.Parse(cardId)))
		{
			text2 += "_f";
			PaintingGetFace += "_f";
		}
		PaintingNormal = "rw-demo-" + text2;
		BattleHeadPath = "CardFace/BattleSelectUnitInfo/zd-tx-" + text2 + ".png";
		PaintingFinallyDialogFace = "zqbd-tx-" + text;
		string text3 = LogicUtils.BattleModleSex(cardId, readOnlyDictionary.get_Item("battle_model"));
		BattleModelPath = Define.ModelPathRoot + text3;
		string text4 = LogicUtils.BattleModleSex(cardId, readOnlyDictionary.get_Item("platform_model"));
		InfrasModelPath = Define.ModelPathRoot + text4;
		InfrasAppendCardId = int.Parse(readOnlyDictionary.get_Item("platform_append_model"));
		BookHeadPath = "dyjm-dy-" + text;
		PaintingPosSY = GetSkinPosOrScale(key, readOnlyDictionary, "painting_pos_sy");
		SpinePosSY = GetSkinPosOrScale(key, readOnlyDictionary, "spine_pos_sy");
		PaintingPosKPF = GetSkinPosOrScale(key, readOnlyDictionary, "painting_pos_kpf");
		SpinePosKPF = GetSkinPosOrScale(key, readOnlyDictionary, "spine_pos_kpf");
		ArmouredPosSy = GetSkinPosOrScale(key, readOnlyDictionary, "armoured_pos_sy");
		ArmouredScaleSy = GetSkinPosOrScale(key, readOnlyDictionary, "armoured_scale_sy");
		ArmouredSpinePosSy = GetSkinPosOrScale(key, readOnlyDictionary, "armouredSpine_pos_sy");
		ArmouredSpineScaleSy = GetSkinPosOrScale(key, readOnlyDictionary, "armouredSpine_scale_sy");
		if (!string.IsNullOrEmpty(readOnlyDictionary.get_Item("use_lv2d_id")))
		{
			SpineNormal = "rw-active-demo-" + LogicUtils.JoinString(cardId, readOnlyDictionary.get_Item("use_lv2d_id"));
		}
		else
		{
			SpineNormal = "rw-active-demo-" + text;
		}
		try
		{
			PaintingPosSJ = GetSkinPosOrScale(key, readOnlyDictionary, "painting_pos_sj");
		}
		catch (Exception ex)
		{
			Debug.LogError("SkinInfo error: " + cardId + "  Error:" + ex.ToString());
		}
		if (!string.IsNullOrEmpty(readOnlyDictionary.get_Item("use_lv2d_id")))
		{
			ArmouredSpineNormal = "rw-active-demo-" + LogicUtils.JoinString(cardId, readOnlyDictionary.get_Item("use_lv2d_id")) + "a";
		}
		else
		{
			ArmouredSpineNormal = "rw-active-demo-" + text + "a";
		}
		AidePictureName = readOnlyDictionary.get_Item("aide_picture_name");
		AidePictureExplain = readOnlyDictionary.get_Item("aide_picture_explain");
		SkinAuthor = readOnlyDictionary.get_Item("skin_author");
		SkinHead = readOnlyDictionary.get_Item("skin_head_image");
		SkinLogo = readOnlyDictionary.get_Item("skin_logo_image");
		SkinNameImage = readOnlyDictionary.get_Item("skin_name_image");
		SkinBackImage1 = readOnlyDictionary.get_Item("skin_back_image1");
		SkinBackImage2 = readOnlyDictionary.get_Item("skin_back_image2");
		SkinBasemap = readOnlyDictionary.get_Item("skin_basemap");
		UnlockPhase = int.Parse(readOnlyDictionary.get_Item("unlock_phase"));
		IsUseAtPf = int.Parse(readOnlyDictionary.get_Item("is_use_at_pf"));
		IsUseLv2D = int.Parse(readOnlyDictionary.get_Item("is_lv2d")) == 1;
		IsUseArmouredLv2D = int.Parse(readOnlyDictionary.get_Item("isArmoured_lv2d")) == 1;
		FinallyDialogPos = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("finallyDialog_pos"), ",");
		FinallyDialogScale = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("finallyDialog_scale"), ",");
		if (FinallyDialogScale == Vector2.zero)
		{
			FinallyDialogScale = Vector2.one;
		}
		PaintingScaleSY = GetSkinPosOrScale(key, readOnlyDictionary, "painting_scale_sy");
		if (PaintingScaleSY == Vector2.zero)
		{
			PaintingScaleSY = Vector2.one;
		}
		SpineScaleSY = GetSkinPosOrScale(key, readOnlyDictionary, "spine_scale_sy");
		if (SpineScaleSY == Vector2.zero)
		{
			SpineScaleSY = Vector2.one;
		}
		PaintingPosMP = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_pos_mp"), ",");
		PaintingScaleMP = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_scale_mp"), ",");
		if (PaintingScaleMP == Vector2.zero)
		{
			PaintingScaleMP = Vector2.one;
		}
		PaintingPosYL = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_pos_yl"), ",");
		PaintingScaleYL = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_scale_yl"), ",");
		if (PaintingScaleYL == Vector2.zero)
		{
			PaintingScaleYL = Vector2.one;
		}
		PaintingScaleXQY = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_scale_xqy"), ",");
		if (PaintingScaleXQY == Vector2.zero)
		{
			PaintingScaleXQY = Vector2.one;
		}
		PaintingScaleBG = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_scale_bg"), ",");
		if (PaintingScaleBG == Vector2.zero)
		{
			PaintingScaleBG = Vector2.one;
		}
		SpineScaleBG = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("spine_scale_bg"), ",");
		if (SpineScaleBG == Vector2.zero)
		{
			SpineScaleBG = Vector2.one;
		}
		PaintingScaleKPF = GetSkinPosOrScale(key, readOnlyDictionary, "painting_scale_kpf");
		if (PaintingScaleKPF == Vector2.zero)
		{
			PaintingScaleKPF = Vector2.one;
		}
		SpineScaleKPF = GetSkinPosOrScale(key, readOnlyDictionary, "spine_scale_kpf");
		if (SpineScaleKPF == Vector2.zero)
		{
			SpineScaleKPF = Vector2.one;
		}
		PaintingPosCk = GetSkinPosOrScale(key, readOnlyDictionary, "painting_pos_ck");
		PaintingScaleCk = GetSkinPosOrScale(key, readOnlyDictionary, "painting_scale_ck");
		if (PaintingScaleCk == Vector2.zero)
		{
			PaintingScaleCk = Vector2.one;
		}
		PaintingPosCkFG = GetSkinPosOrScale(key, readOnlyDictionary, "painting_pos_ckfg");
		PaintingScaleCkFG = GetSkinPosOrScale(key, readOnlyDictionary, "painting_scale_ckfg");
		if (PaintingScaleCkFG == Vector2.zero)
		{
			PaintingScaleCkFG = Vector2.one;
		}
		PaintingEndCk = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_end_ck"), ",");
		PaintingScaleSJ = GetSkinPosOrScale(key, readOnlyDictionary, "painting_scale_sj");
		if (PaintingScaleSJ == Vector2.zero)
		{
			PaintingScaleSJ = Vector2.one;
		}
		if (!string.IsNullOrEmpty(readOnlyDictionary.get_Item("painting_scale_min_sj")))
		{
			PaintingScaleMinSJ = float.Parse(readOnlyDictionary.get_Item("painting_scale_min_sj"));
			if (PaintingScaleMinSJ == 0f)
			{
				PaintingScaleMinSJ = 0.5f;
			}
		}
		else
		{
			PaintingScaleMinSJ = 0.5f;
		}
		if (!string.IsNullOrEmpty(readOnlyDictionary.get_Item("painting_scale_max_sj")))
		{
			PaintingScaleMaxSJ = float.Parse(readOnlyDictionary.get_Item("painting_scale_max_sj"));
			if (PaintingScaleMaxSJ == 0f)
			{
				PaintingScaleMaxSJ = 1.5f;
			}
		}
		else
		{
			PaintingScaleMaxSJ = 1.5f;
		}
		if (!string.IsNullOrEmpty(readOnlyDictionary.get_Item("painting_scale_min_pf")))
		{
			PaintingScaleMinPf = float.Parse(readOnlyDictionary.get_Item("painting_scale_min_pf"));
			if (PaintingScaleMinPf == 0f)
			{
				PaintingScaleMinPf = 0.5f;
			}
		}
		else
		{
			PaintingScaleMinPf = 0.5f;
		}
		if (!string.IsNullOrEmpty(readOnlyDictionary.get_Item("painting_scale_max_pf")))
		{
			PaintingScaleMaxPf = float.Parse(readOnlyDictionary.get_Item("painting_scale_max_pf"));
			if (PaintingScaleMaxPf == 0f)
			{
				PaintingScaleMaxPf = 1.5f;
			}
		}
		else
		{
			PaintingScaleMaxPf = 0.5f;
		}
		PaintingScaleXl = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_scale_xl"), ",");
		if (PaintingScaleXl == Vector2.zero)
		{
			PaintingScaleXl = Vector2.one;
		}
		TalkPosRight = GetSkinPosOrScale(key, readOnlyDictionary, "talk_pos_right");
		TalkScaleRight = GetSkinPosOrScale(key, readOnlyDictionary, "talk_scale_right");
		if (TalkScaleRight == Vector2.zero)
		{
			TalkScaleRight = Vector2.one;
		}
		TalkPosLeft = GetSkinPosOrScale(key, readOnlyDictionary, "talk_pos_left");
		TalkScaleLeft = GetSkinPosOrScale(key, readOnlyDictionary, "talk_scale_left");
		if (TalkScaleLeft == Vector2.zero)
		{
			TalkScaleLeft = Vector2.one;
		}
		TalkPosMiddle = GetSkinPosOrScale(key, readOnlyDictionary, "talk_pos_middle");
		TalkScaleMiddle = GetSkinPosOrScale(key, readOnlyDictionary, "talk_scale_middle");
		if (TalkScaleMiddle == Vector2.zero)
		{
			TalkScaleMiddle = Vector2.one;
		}
		PaintingPosQh = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_pos_qh"), ",");
		if (PaintingPosQh == Vector2.zero)
		{
			PaintingPosQh = new Vector2(550f, -50f);
		}
		PaintingScaleQh = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_scale_qh"), ",");
		if (PaintingScaleQh == Vector2.zero)
		{
			PaintingScaleQh = new Vector2(0.9f, 0.9f);
		}
		PaintingPosXlQh = GetSkinPosOrScale(key, readOnlyDictionary, "painting_pos_xlqh");
		PaintingScaleXlQh = GetSkinPosOrScale(key, readOnlyDictionary, "painting_scale_xlqh");
		if (PaintingScaleXlQh == Vector2.zero)
		{
			PaintingScaleXlQh = Vector2.one;
		}
		PaintingPosQn = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_pos_qn"), ",");
		PaintingScaleQn = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_scale_qn"), ",");
		if (PaintingScaleQn == Vector2.zero)
		{
			PaintingScaleQn = Vector2.one;
		}
		PaintingScaleJn = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_scale_jn"), ",");
		if (PaintingScaleJn == Vector2.zero)
		{
			PaintingScaleJn = Vector2.one;
		}
		PaintingPosDa = GetSkinPosOrScale(key, readOnlyDictionary, "painting_pos_da");
		PaintingScaleDa = GetSkinPosOrScale(key, readOnlyDictionary, "painting_scale_da");
		if (PaintingScaleDa == Vector2.zero)
		{
			PaintingScaleDa = Vector2.one;
		}
		PaintingPosPf = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_pos_pf"), ",");
		PaintingScalePf = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_scale_pf"), ",");
		if (PaintingScalePf == Vector2.zero)
		{
			PaintingScalePf = Vector2.one;
		}
		PaintingPosPf2 = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_pos_pf2"), ",");
		PaintingScalePf2 = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_scale_pf2"), ",");
		if (PaintingScalePf2 == Vector2.zero)
		{
			PaintingScalePf2 = Vector2.one;
		}
		SpinePosPf = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("spine_pos_pf"), ",");
		SpineScalePf = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("spine_scale_pf"), ",");
		if (SpineScalePf == Vector2.zero)
		{
			SpineScalePf = Vector2.one;
		}
		SkinNamePos = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("skin_name_pos"), ",");
		SkinNameScale = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("skin_name_scale"), ",");
		if (SkinNameScale == Vector2.zero)
		{
			SkinNameScale = Vector2.one;
		}
		SkinPosBack1 = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("skin_pos_back1"), ",");
		SkinScaleBack1 = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("skin_scale_back1"), ",");
		if (SkinScaleBack1 == Vector2.zero)
		{
			SkinScaleBack1 = Vector2.one;
		}
		SkinPosBack2 = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("skin_pos_back2"), ",");
		SkinScaleBack2 = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("skin_scale_back2"), ",");
		if (SkinScaleBack2 == Vector2.zero)
		{
			SkinScaleBack2 = Vector2.one;
		}
		PaintingBattlePosJl = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_battle_pos_jl"), ",");
		PaintingBattleScaleJl = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_battle_scale_jl"), ",");
		if (PaintingBattleScaleJl == Vector2.zero)
		{
			PaintingBattleScaleJl = Vector2.one;
		}
		PaintingBattlePosXx = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_battle_pos_xx"), ",");
		PaintingBattleScaleXx = LogicUtils.StringToVector2(readOnlyDictionary.get_Item("painting_battle_scale_xx"), ",");
		if (PaintingBattleScaleXx == Vector2.zero)
		{
			PaintingBattleScaleXx = Vector2.one;
		}
	}

	private string GetDamagePreviewHeadPath(string cardId, string skinId)
	{
		bool flag = false;
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in LogicCache.DicCardCommanderConfig)
		{
			IReadOnlyDictionary<string, string> value = item.Value;
			list.Add(value.get_Item("id"));
		}
		PlayerModel model = LocalPlayer.inst.model;
		if (model.sex == 1 && list.Contains(cardId.Substring(0, 4)))
		{
			flag = true;
		}
		int key = int.Parse(cardId);
		if (!LogicCache.DicCardConfig.ContainsKey(key))
		{
			return string.Empty;
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardConfig.get_Item(key);
		string text = readOnlyDictionary.get_Item("is_exchange_face");
		return "CardFace/zqbd-tx/zqbd-tx-" + cardId + "_" + skinId + ((!flag) ? ".png" : "_f.png");
	}

	private Vector2 GetSkinPosOrScale(string key, IReadOnlyDictionary<string, string> skinConfig, string str, bool onlyInJson = false)
	{
		if (skinPosJson == null)
		{
			skinPosJson = new Dictionary<string, Dictionary<string, object>>();
			TextAsset textAsset = WMResources.Load<TextAsset>("Battle/other/SkinPos.json.txt", showErrorIfNotExisted: false);
			if (textAsset == null)
			{
				if (onlyInJson)
				{
					return Vector2.zero;
				}
				return GetSkillPosOrScaleInConfig(skinConfig, str);
			}
			object obj = WMJson.Deserialize(textAsset.text);
			Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
			foreach (KeyValuePair<string, object> item in dictionary)
			{
				Dictionary<string, object> value = item.Value as Dictionary<string, object>;
				skinPosJson.Add(item.Key, value);
			}
		}
		if (skinPosJson.ContainsKey(key))
		{
			Dictionary<string, object> dictionary2 = skinPosJson.get_Item(key);
			if (dictionary2.ContainsKey(str))
			{
				return LogicUtils.StringToVector2(dictionary2.get_Item(str).ToString(), ",");
			}
			if (onlyInJson)
			{
				return Vector2.zero;
			}
			return GetSkillPosOrScaleInConfig(skinConfig, str);
		}
		if (onlyInJson)
		{
			return Vector2.zero;
		}
		return GetSkillPosOrScaleInConfig(skinConfig, str);
	}

	public static void SaveSkinPosToJson(string key, string posStr, string posVal, string scaleStr, string scaleVal)
	{
		if (skinPosJson.ContainsKey(key))
		{
			skinPosJson.get_Item(key).set_Item(posStr, (object)posVal);
			skinPosJson.get_Item(key).set_Item(scaleStr, (object)scaleVal);
		}
		else
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item(posStr, (object)posVal);
			dictionary.set_Item(scaleStr, (object)scaleVal);
			skinPosJson.set_Item(key, dictionary);
		}
		SkinInfoCache.inst.Clear();
		CardManager.Inst.ReStartupInEditorTest();
		string text = WMJson.Serialize(skinPosJson);
		string text2 = Path.Combine(Application.dataPath, "./ResourcesHot/Battle/other/SkinPos.json.txt");
		Debug.LogError("文件保存成功，请提交SVN即可。文件字符数：" + text.Length + "，文件路径：" + text2);
		WMUtilFile.IOWriteUTF8(text2, text);
	}

	private Vector2 GetSkillPosOrScaleInConfig(IReadOnlyDictionary<string, string> skinConfig, string str)
	{
		return LogicUtils.StringToVector2(skinConfig.get_Item(str), ",");
	}
}
