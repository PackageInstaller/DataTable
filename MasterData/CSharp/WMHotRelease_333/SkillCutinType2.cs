using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillCutinType2 : SkillCutinBase
{
	private RawImage headIcon;

	private Text skillNameText;

	private Text skillNameShadowText;

	private RectTransform _rectTransform;

	private Camera _mapCamera;

	private Camera _uiCamera;

	private BaseUnitCtrl _caster;

	private bool _updataPos;

	private bool _needOffset;

	public static SkillCutinType2 Create(Transform parent)
	{
		Transform transform = Common.AddChild(parent, "ScenePrefabs/Battle/BattleUI/BattleCutin_2.prefab");
		SkillCutinType2 skillCutinType = transform.gameObject.AddHotComponent<SkillCutinType2>();
		skillCutinType.Init();
		return skillCutinType;
	}

	protected override void Init()
	{
		base.Init();
		headIcon = transform.Find("headicon").GetComponent<RawImage>();
		skillNameText = transform.Find("text/Text").GetComponent<Text>();
		skillNameShadowText = transform.Find("text/Text_shadow").GetComponent<Text>();
		_rectTransform = transform as RectTransform;
		_mapCamera = UIRootCtrl.inst.defaultCamera;
		_uiCamera = UIRootCtrl.inst.uiCamera;
		Hide();
	}

	protected override void RefreshUI(SkillBase skillBase, BaseUnitCtrl caster)
	{
		gameObject.SetActive(value: true);
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in LogicCache.DicCardCommanderConfig)
		{
			IReadOnlyDictionary<string, string> value = item.Value;
			list.Add(value.get_Item("id"));
		}
		PlayerModel model = LocalPlayer.inst.model;
		string text = caster.model.skinId.ToString();
		if (model.sex == 1 && list.Contains(caster.model.cardId.ToString().Substring(0, 4)))
		{
			text += "_f";
		}
		WMResourcesHelper.LoadTextureToRawImage(headIcon, "Textures/CardFace/CutinHead/headicon_02/ui-zd-xxg-" + caster.model.cardId + "_" + text + ".png", (Texture tex) =>
		{
			headIcon.SetNativeSize();
		});
		skillNameText.text = skillBase.Name;
		skillNameShadowText.text = skillBase.Name;
		_caster = caster;
		_updataPos = true;
		_needOffset = _caster.model.unitForcesData.CanOperate;
	}

	protected override void Hide()
	{
		_updataPos = false;
		headIcon.gameObject.SetActive(value: false);
		gameObject.SetActive(value: false);
	}

	public override void Update()
	{
		if (_updataPos)
		{
			UpdatePosition(_caster);
		}
	}

	private void UpdatePosition(BaseUnitCtrl caster)
	{
		Vector3 vector = ((!_needOffset) ? ((Vector3)RectTransformUtility.WorldToScreenPoint(_mapCamera, caster.view.headAnchor.position)) : ((Vector3)RectTransformUtility.WorldToScreenPoint(_mapCamera, caster.view.headAnchor.position + caster.view.cutInOffset)));
		RectTransform component = transform.parent.GetComponent<RectTransform>();
		Vector2 localPoint = Vector2.zero;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(component, vector, _uiCamera, out localPoint);
		_rectTransform.localPosition = localPoint;
	}
}
