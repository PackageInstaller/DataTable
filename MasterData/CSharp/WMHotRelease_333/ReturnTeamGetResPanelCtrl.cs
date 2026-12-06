using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReturnTeamGetResPanelCtrl : ActivityBaseCtrl
{
	public RawImage TitleImage;

	public Transform ResParent;

	public Text Time;

	private long _endTime;

	private ReturnTeamSceneCtrl _returnTeamSceneCtrl;

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(TitleImage, "Textures/Activity/ui-hg-gljjh-bt.png");
	}

	public override void InitReturnTeam(int activityId, ReturnTeamSceneCtrl returnTeamSceneCtrl)
	{
		_activityId = activityId;
		_returnTeamSceneCtrl = returnTeamSceneCtrl;
		_endTime = LocalPlayer.inst.model.return_team_closeTime;
		string text = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId).get_Item("disposable_sign_award");
		string[] array = text.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('-');
			ActivityResItemCtrl item = ActivityResItemCtrl.GetItem(ResParent.gameObject);
			item.ShowResUIWithoutCount(array2[1], isJump: false, "ui-hg-gljjh-zs3");
		}
		StartCoroutine(ShowCD());
	}

	public void OnClick()
	{
		if (!ActivitySceneCtrl.CheckActivityIsOpen(_activityId))
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1685"));
			return;
		}
		string res = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId).get_Item("disposable_sign_award");
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("res", (object)res);
		dictionary.set_Item("activityId", (object)_activityId);
		RpcClient.inst.RpcWait("main.logic_activity.on_one_day_sign_in_get_awards", dictionary, (object rst) =>
		{
			CommonResSceneCtrl.inst.ShowItems(res, (bool close) =>
			{
				_returnTeamSceneCtrl.CompleteActivityDelete(_activityId);
			}, isDrawCard: false);
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	protected IEnumerator ShowCD()
	{
		while (true)
		{
			int deltaS = (int)(_endTime - RpcClient.inst.ServerTime);
			Time.text = string.Format(HotBehaviour.LANG("1378"), (deltaS / 86400).ToString(), (deltaS % 86400 / 3600).ToString("00"));
			if (deltaS <= 0)
			{
				break;
			}
			yield return new WaitForSeconds(1f);
		}
	}
}
