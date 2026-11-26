using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.UI;
using Lens.Gameplay.Scenario;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellScenarioTrialSettlementScore : UIModule
{
	protected const string IMG_TRIALNAME = "img_trialname";

	protected const string GO_STAR_DOWN1 = "go_starDown1";

	protected const string GO_START_NO_DOWN1 = "go_startNoDown1";

	protected const string GO_STAR_DOWN2 = "go_starDown2";

	protected const string GO_START_NO_DOWN2 = "go_startNoDown2";

	protected const string GO_STAR_DOWN3 = "go_starDown3";

	protected const string GO_START_NO_DOWN3 = "go_startNoDown3";

	protected const string TXT_SCORE = "txt_score";

	protected LImageBinderWrap<string> m_imgTrialname;

	protected GameObjectBinderWrapBool m_goStarDown1;

	protected GameObjectBinderWrapBool m_goStartNoDown1;

	protected GameObjectBinderWrapBool m_goStarDown2;

	protected GameObjectBinderWrapBool m_goStartNoDown2;

	protected GameObjectBinderWrapBool m_goStarDown3;

	protected GameObjectBinderWrapBool m_goStartNoDown3;

	protected LTextMeshProUGUIBinderWrap<string> m_txtScore;

	protected const string ANIMATION_ROOT = "animation_root";

	protected Animation m_animationRoot;

	private int _activityId;

	private TrialInfo _trialInfo;

	private int _index;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgTrialname = new LImageBinderWrap<string>("img_trialname", bind);
		m_goStarDown1 = new GameObjectBinderWrapBool("go_starDown1", bind);
		m_goStartNoDown1 = new GameObjectBinderWrapBool("go_startNoDown1", bind);
		m_goStarDown2 = new GameObjectBinderWrapBool("go_starDown2", bind);
		m_goStartNoDown2 = new GameObjectBinderWrapBool("go_startNoDown2", bind);
		m_goStarDown3 = new GameObjectBinderWrapBool("go_starDown3", bind);
		m_goStartNoDown3 = new GameObjectBinderWrapBool("go_startNoDown3", bind);
		m_txtScore = new LTextMeshProUGUIBinderWrap<string>("txt_score", bind);
		m_animationRoot = bind.GetComponent<Animation>("animation_root");
	}

	public override void Created()
	{
	}

	public void Init(int activityId, int index, TrialInfo data)
	{
		_activityId = activityId;
		_trialInfo = data;
		_index = index;
		RefreshView();
	}

	public void PrepareEntranceAnimation()
	{
		SampleEntranceAnimationFirstFrame();
		gameObject.SetActive(value: false);
	}

	public void PlayEntranceAnimation()
	{
		gameObject.SetActive(value: true);
		if (SampleEntranceAnimationFirstFrame())
		{
			m_animationRoot.Play();
		}
	}

	private bool SampleEntranceAnimationFirstFrame()
	{
		if (m_animationRoot == null || m_animationRoot.clip == null)
		{
			return false;
		}
		m_animationRoot.Stop();
		AnimationState animationState = m_animationRoot.get_Item(m_animationRoot.clip.name);
		if (animationState == null)
		{
			return false;
		}
		animationState.time = 0f;
		animationState.speed = 1f;
		animationState.weight = 1f;
		animationState.wrapMode = WrapMode.Once;
		animationState.enabled = true;
		m_animationRoot.Sample();
		animationState.enabled = false;
		return true;
	}

	private void RefreshView()
	{
		int num = 0;
		int num2 = 0;
		if (_trialInfo.trialId > 0)
		{
			num = _trialInfo.star;
			num2 = _trialInfo.score;
		}
		m_imgTrialname.Value = GetTrialImg(_index);
		m_txtScore.Value = num2.ToString();
		m_goStarDown1.Value = num > 0;
		m_goStartNoDown1.Value = num <= 0;
		m_goStarDown2.Value = num > 1;
		m_goStartNoDown2.Value = num <= 1;
		m_goStarDown3.Value = num > 2;
		m_goStartNoDown3.Value = num <= 2;
	}

	private string GetTrialImg(int trialIndex)
	{
		if (trialIndex < 1 || trialIndex > 3)
		{
			return "";
		}
		if (_activityId != 60002)
		{
			return StringTool.Format("UI/Atlas/Scenario/tex_cul101010_end_word_{0:D2}.PNG", trialIndex + 2);
		}
		return StringTool.Format("UI/Atlas/Scenario_Cul104001/tex_cul104001_end_word_{0:D2}.PNG", trialIndex + 2);
	}
}
