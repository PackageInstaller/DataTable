using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleSoulEssenceCard : UIModule
{
	protected const string LAY3_R = "Lay3_R";

	protected const string LAY3_SR = "Lay3_SR";

	protected const string LAY3_SSR = "Lay3_SSR";

	protected const string LAY4_R = "Lay4_R";

	protected const string LAY4_SR = "Lay4_SR";

	protected const string LAY4_SSR = "Lay4_SSR";

	protected const string LAY5_R = "Lay5_R";

	protected const string LAY5_SR = "Lay5_SR";

	protected const string LAY5_SSR = "Lay5_SSR";

	protected const string PAINTING_SCALER_PATH = "paintingScalerPath";

	protected const string IMG_SIGN = "img_sign";

	protected GameObjectBinderWrapBool m_lay3R;

	protected GameObjectBinderWrapBool m_lay3Sr;

	protected GameObjectBinderWrapBool m_lay3Ssr;

	protected GameObjectBinderWrapBool m_lay4R;

	protected GameObjectBinderWrapBool m_lay4Sr;

	protected GameObjectBinderWrapBool m_lay4Ssr;

	protected GameObjectBinderWrapBool m_lay5R;

	protected GameObjectBinderWrapBool m_lay5Sr;

	protected GameObjectBinderWrapBool m_lay5Ssr;

	protected LPaintingScalerBinderWrap<string> m_paintingScalerPath;

	protected LImageBinderWrap<string> m_imgSign;

	protected const string ADJUST = "Adjust";

	protected const string FOLLOW_MOTION = "followMotion";

	protected RectTransform m_adjust;

	protected SoulessenceFollowMotion m_followMotion;

	private static readonly Dictionary<int, string> QualitySignPathMap = new Dictionary<int, string>
	{
		{ 2, "Assets/ResourcesAssets/UI/Texture/SoulEssence/tex_gacha_soulessence_sign_3.png" },
		{ 3, "Assets/ResourcesAssets/UI/Texture/SoulEssence/tex_gacha_soulessence_sign_4.png" },
		{ 4, "Assets/ResourcesAssets/UI/Texture/SoulEssence/tex_gacha_soulessence_sign_5.png" }
	};

	public int m_configId;

	public bool m_isCanRotate;

	public override void BindComponent()
	{
		base.BindComponent();
		m_adjust = bind.GetComponent<RectTransform>("Adjust");
		m_followMotion = bind.GetComponent<SoulessenceFollowMotion>("followMotion");
		m_lay3R = new GameObjectBinderWrapBool("Lay3_R", bind);
		m_lay3Sr = new GameObjectBinderWrapBool("Lay3_SR", bind);
		m_lay3Ssr = new GameObjectBinderWrapBool("Lay3_SSR", bind);
		m_lay4R = new GameObjectBinderWrapBool("Lay4_R", bind);
		m_lay4Sr = new GameObjectBinderWrapBool("Lay4_SR", bind);
		m_lay4Ssr = new GameObjectBinderWrapBool("Lay4_SSR", bind);
		m_lay5R = new GameObjectBinderWrapBool("Lay5_R", bind);
		m_lay5Sr = new GameObjectBinderWrapBool("Lay5_SR", bind);
		m_lay5Ssr = new GameObjectBinderWrapBool("Lay5_SSR", bind);
		m_paintingScalerPath = new LPaintingScalerBinderWrap<string>("paintingScalerPath", bind);
		m_imgSign = new LImageBinderWrap<string>("img_sign", bind);
	}

	public override void Created()
	{
	}

	public void InitModule(int soulEssenceConfigId, bool isCanRotate, ModuleSoulEssenceCardType type, Action onLoaded = null, bool deferOffsetToReady = false)
	{
		m_configId = soulEssenceConfigId;
		m_isCanRotate = isCanRotate;
		TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(m_configId);
		int rarity = data.rarity;
		RefreshRarityLayer(rarity);
		RefreshQualitySign(rarity);
		string value = ((data.resourcePath != null && data.resourcePath.Length != 0) ? data.resourcePath[0] : string.Empty);
		LPaintingScaler scaler = m_paintingScalerPath.bindData.obj as LPaintingScaler;
		bool flag = scaler != null && !string.IsNullOrEmpty(value);
		bool deferOffset = flag & deferOffsetToReady;
		if (flag)
		{
			scaler.loadCallBack = () =>
			{
				scaler.loadCallBack = null;
				if (deferOffset)
				{
					SetOffset(type);
				}
				onLoaded?.Invoke();
			};
		}
		else if (scaler != null)
		{
			scaler.loadCallBack = null;
		}
		m_paintingScalerPath.Value = value;
		if (!flag)
		{
			onLoaded?.Invoke();
		}
		m_followMotion.enabled = m_isCanRotate;
		if (!deferOffset)
		{
			SetOffset(type);
		}
	}

	private void RefreshRarityLayer(int rarity)
	{
		m_lay3R.Value = rarity == 2;
		m_lay3Sr.Value = rarity == 3;
		m_lay3Ssr.Value = rarity == 4;
		m_lay4R.Value = rarity == 2;
		m_lay4Sr.Value = rarity == 3;
		m_lay4Ssr.Value = rarity == 4;
		m_lay5R.Value = rarity == 2;
		m_lay5Sr.Value = rarity == 3;
		m_lay5Ssr.Value = rarity == 4;
	}

	private void RefreshQualitySign(int rarity)
	{
		m_imgSign.Value = GetQualitySignPath(rarity);
	}

	private static string GetQualitySignPath(int rarity)
	{
		if (!QualitySignPathMap.TryGetValue(rarity, out var value))
		{
			return string.Empty;
		}
		return value;
	}

	public void SetLimitMouseRange(bool limit, float minX, float maxX, float minY, float maxY)
	{
		if (m_followMotion != null)
		{
			m_followMotion.SetLimitMouseRange(limit, minX, maxX, minY, maxY);
		}
	}

	public void SetOffset(ModuleSoulEssenceCardType type)
	{
		string offsetZoom = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(m_configId).offsetZoom;
		if (type == ModuleSoulEssenceCardType.None)
		{
			return;
		}
		TDProfileImageOffset data = TDBaseTable<TDProfileImageOffsetTable, TDProfileImageOffset, VString>.GetData(offsetZoom.ToVString());
		if (data != null)
		{
			if (data.offsetPos != null && data.offsetPos.Count >= 2)
			{
				m_adjust.anchoredPosition = new Vector2(data.offsetPos.get_Item(0), data.offsetPos.get_Item(1));
			}
			if (data.offsetScale != null && data.offsetScale.Count >= 2)
			{
				m_adjust.localScale = new Vector2(data.offsetScale.get_Item(0), data.offsetScale.get_Item(1));
			}
		}
	}

	public void SetCanRotate(bool isCanRotate)
	{
		m_isCanRotate = isCanRotate;
		m_followMotion.enabled = m_isCanRotate;
	}
}
