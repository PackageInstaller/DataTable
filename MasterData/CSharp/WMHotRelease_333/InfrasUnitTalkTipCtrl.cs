using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using UnityEngine.UI;

public class InfrasUnitTalkTipCtrl : HotBehaviour
{
	public Image TipImg;

	public Text Talk;

	private RectTransform _parentRectTransform;

	private Camera _uiCamera;

	private int _cardId;

	public float MaxWidth = 410f;

	public static InfrasUnitTalkTipCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Infrastructure/InfrasUnitTalkTip", -1, string.Empty).GetHotComponent<InfrasUnitTalkTipCtrl>();
	}

	public void Show(int cardId, int voiceId)
	{
		_cardId = cardId;
		_uiCamera = UIRootCtrl.inst.uiCamera;
		_parentRectTransform = transform.parent.GetComponent<RectTransform>();
		gameObject.SetActive(value: true);
		transform.localScale = Vector2.one;
		Dictionary<string, string> voiceDetailBySkinId = CardVoiceManger.GetVoiceDetailBySkinId(voiceId, _cardId);
		Talk.text = voiceDetailBySkinId.get_Item("voice_desc");
		FontAreaChangesWidth();
		FontAreaChangesHeight();
	}

	public void OnEnable()
	{
		CinemachineCore.CameraUpdatedEvent.AddListener(UpdatePosition);
	}

	public void OnDisable()
	{
		CinemachineCore.CameraUpdatedEvent.RemoveListener(UpdatePosition);
	}

	private void UpdatePosition(CinemachineBrain cine)
	{
		if (InfrasUnitManager.Inst.DicInfrasUnitCtrls.ContainsKey(_cardId))
		{
			Transform transform = InfrasUnitManager.Inst.DicInfrasUnitCtrls.get_Item(_cardId).gameObject.transform;
			Vector3 position = transform.position;
			Vector3 vector = RectTransformUtility.WorldToScreenPoint(UIRootCtrl.inst.defaultCamera, position);
			Vector2 localPoint = Vector2.zero;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(_parentRectTransform, vector, _uiCamera, out localPoint);
			float x = InfrasUnitManager.Inst.DicInfrasUnitCtrls.get_Item(_cardId).gameObject.transform.localScale.x;
			base.transform.localPosition = new Vector3(localPoint.x, localPoint.y + 215f * x, transform.localPosition.z);
			base.transform.localScale = InfrasUnitManager.Inst.DicInfrasUnitCtrls.get_Item(_cardId).gameObject.transform.localScale;
		}
	}

	public void FontAreaChangesHeight()
	{
		RectTransform component = Talk.GetComponent<RectTransform>();
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, component.rect.size.x);
		float preferredHeight = Talk.preferredHeight;
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, preferredHeight);
		FatherAreaChangesHeight(preferredHeight);
	}

	private void FatherAreaChangesHeight(float preferredHeight)
	{
		RectTransform component = TipImg.GetComponent<RectTransform>();
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, component.rect.size.x);
		float size = preferredHeight + 94f;
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
	}

	public void FontAreaChangesWidth()
	{
		RectTransform rectTransform = Talk.rectTransform;
		rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, rectTransform.rect.size.y);
		float num = Talk.preferredWidth;
		if (num >= MaxWidth)
		{
			num = MaxWidth;
		}
		rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num);
		FatherAreaChangesWidth(num);
	}

	private void FatherAreaChangesWidth(float preferredWidth)
	{
		RectTransform component = TipImg.GetComponent<RectTransform>();
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, component.rect.size.y);
		float size = preferredWidth + 70f;
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
	}
}
