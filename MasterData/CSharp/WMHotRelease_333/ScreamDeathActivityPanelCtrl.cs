using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScreamDeathActivityPanelCtrl : ActivityBaseCtrl
{
	public RawImage TitleLogo;

	public Text Desc;

	public Transform ResParent;

	public Text ActivityLastTime;

	private Coroutine _coroutine;

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(TitleLogo, "Textures/ScreamDeathActivity/ui-jxss-ctwp.png", (Texture text) =>
		{
			TitleLogo.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
		});
	}

	private void OnEnable()
	{
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
			_coroutine = StartCoroutine(ChangeCd(LocalPlayer.inst.model.activation_close_activity_ids.get_Item(_activityId), _coroutine, ActivityLastTime));
		}
	}

	public override void Init(int activityId, ActivitySceneCtrl activitySceneCtrl)
	{
		_activityId = activityId;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId);
		string[] array = readOnlyDictionary.get_Item("custom_param").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			ActivityResItemCtrl item = ActivityResItemCtrl.GetItem(ResParent.gameObject);
			item.ShowResUIWithoutCount(array[i], isJump: false, "ui-hd-jxss-bg2");
		}
		Desc.text = readOnlyDictionary.get_Item("desc").ToString();
		Desc.rectTransform.sizeDelta = new Vector2(Desc.rectTransform.sizeDelta.x, Desc.preferredHeight + 1f);
		_coroutine = StartCoroutine(ChangeCd(LocalPlayer.inst.model.activation_close_activity_ids.get_Item(_activityId), _coroutine, ActivityLastTime));
	}

	public void OnClick()
	{
		if (!ActivitySceneCtrl.CheckActivityIsOpen(_activityId))
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1685"));
		}
		else
		{
			WMSceneManager.inst.Forward(Scenes.ScreamDeathActivityScene);
		}
	}
}
