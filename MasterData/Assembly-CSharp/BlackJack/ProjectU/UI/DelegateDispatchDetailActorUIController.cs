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

	public void UpdateView(int p1, bool p2, bool p3)
	{
		if (p3 & p2)
		{
			m_icon.sprite = AssetUtility.GetSprite("Assets/GameProject/RuntimeAssets/UI/UIImage/Icon01/Head01_ABS/ShanHeZhi_XieLi_HeadIcon.png@ShanHeZhi_XieLi_HeadIcon");
			m_icon.enabled = true;
			m_frame.enabled = false;
			SetState(p1: false, p2: true);
		}
		else
		{
			UIUtility.SetSmallHeadIcon(m_icon, m_frame, p1);
			SetState(p2, p3);
		}
	}

	private void SetState(bool p1, bool p2)
	{
		string empty = string.Empty;
		empty = ((!p1) ? GetStateName(p2 ? EState.CooperateNormal : EState.Normal) : GetStateName((!p2) ? EState.Empty : EState.CooperateEmpty));
		m_mainStateCtrl.SetToUIStateExtra(empty);
	}

	private string GetStateName(EState p1)
	{
		return p1 switch
		{
			EState.Normal => "Normal", 
			EState.Empty => "Empty", 
			EState.CooperateNormal => "CooperateNormal", 
			EState.CooperateEmpty => "CooperateEmpty", 
			_ => string.Empty, 
		};
	}
}
