using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateDispatchDetailActorUIController : UIControllerBase
{
	public enum EState
	{
		Normal,
		Empty,
		CooperateNormal,
		CooperateEmpty
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_icon;

	[AutoBind("./Frame", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_frame;

	public void UpdateView(int _1, bool _1, bool _1)
	{
		if (_1 & _1)
		{
			m_icon.sprite = AssetUtility.GetSprite("Assets/GameProject/RuntimeAssets/UI/UIImage/Icon01/Head01_ABS/ShanHeZhi_XieLi_HeadIcon.png@ShanHeZhi_XieLi_HeadIcon");
			m_icon.enabled = true;
			m_frame.enabled = false;
			SetState(false, true);
		}
		else
		{
			UIUtility.SetSmallHeadIcon(m_icon, m_frame, _1);
			SetState(_1, _1);
		}
	}

	private void SetState(bool _1, bool _1)
	{
		string empty = string.Empty;
		empty = ((!_1) ? GetStateName(_1 ? EState.CooperateNormal : EState.Normal) : GetStateName((!_1) ? EState.Empty : EState.CooperateEmpty));
		m_mainStateCtrl.SetToUIStateExtra(empty);
	}

	private string GetStateName(EState _1)
	{
		return _1 switch
		{
			EState.Normal => "Normal", 
			EState.Empty => "Empty", 
			EState.CooperateNormal => "CooperateNormal", 
			EState.CooperateEmpty => "CooperateEmpty", 
			_ => string.Empty, 
		};
	}
}
