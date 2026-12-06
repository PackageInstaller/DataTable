using UnityEngine;
using UnityEngine.UI;

public class BattleTipSettingCtrl : HotBehaviour
{
	public BattleSettingBtnCtrl Btn;

	public Text Win;

	public Text Fail;

	public Text[] Starts;

	public GameObject StartsParent;

	public void Init()
	{
		Btn.Init(bool.Parse(Cookie.GetPrivate("IsTipShow", "true")));
		Btn.SetClickCallBack(onBtnChange);
		Win.text = GameCtrl.inst.MapInfo.desc;
		Fail.text = GameCtrl.inst.MapInfo.failDesc;
		bool active = true;
		if (GameCtrl.inst.MapInfo.type == MapType.Novice || GameCtrl.inst.MapInfo.type == MapType.Resource || (string.IsNullOrEmpty(GameCtrl.inst.MapInfo.star1Desc) && string.IsNullOrEmpty(GameCtrl.inst.MapInfo.star2Desc)))
		{
			active = false;
		}
		StartsParent.SetActive(active);
		Starts[0].text = GameCtrl.inst.MapInfo.star1Desc;
		Starts[1].text = GameCtrl.inst.MapInfo.star2Desc;
		Starts[2].text = GameCtrl.inst.MapInfo.star3Desc;
	}

	private void onBtnChange(bool isChange)
	{
		Cookie.SetPrivate("IsTipShow", isChange.ToString());
	}
}
