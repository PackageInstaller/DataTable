using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class FlymsgExploreComplete : FlymsgModule
{
	private const string txt_name = "txt_name";

	private const string txt_name_white = "txt_name_white";

	private const string img_icon = "img_icon";

	private Animation anim;

	private RectTransform rectTrans;

	private ExplorationMissionInfo popup;

	private int timerID;

	private int timerID_doHide;

	public override void Created()
	{
		base.Created();
		anim = gameObject.GetComponent<Animation>();
		rectTrans = gameObject.GetComponent<RectTransform>();
	}

	protected override void SetData(object data)
	{
		popup = (data as ExplorationMissionInfo) ?? new ExplorationMissionInfo();
	}

	public override void OnShow()
	{
		base.OnShow();
		rectTrans.localScale = Vector3.one;
		rectTrans.anchoredPosition = new Vector2(0f, -67f);
		TDExplore data = TDBaseTable<TDExploreTable, TDExplore, int>.GetData((int)popup.explorationId);
		if (data != null)
		{
			TDWorldCity data2 = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(data.regionid);
			FormatLangString langString = FormatLangString.Get(TDWordsTable.GetData("explore_complete_remind").words, data2.city, data.exploreName.value);
			bind.Get<LTextMeshProUGUI>("txt_name").SetLangString(langString);
			bind.Get<LTextMeshProUGUI>("txt_name_white").SetLangString(langString);
			bind.SetString("img_icon", "UI/Atlas/Explore/tex_explore_icon_rk01.png");
			if (anim != null)
			{
				anim.Stop();
				anim.Play("anim_home_tips_show");
			}
			timerID = TimerMgr.instance.Once(OnAnimShowPlayEnd, 2f);
		}
		else
		{
			CloseFlymsg();
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		TimerMgr.instance.Stop(timerID);
		TimerMgr.instance.Stop(timerID_doHide);
	}

	private void OnAnimShowPlayEnd(float t)
	{
		Animation component = gameObject.GetComponent<Animation>();
		if (component != null)
		{
			component.Stop();
			component.Play("anim_home_tips_hide");
		}
		timerID_doHide = TimerMgr.instance.Once(OnAnimHidePlayEnd, 0.167f);
	}

	private void OnAnimHidePlayEnd(float t)
	{
		CloseFlymsg();
	}
}
