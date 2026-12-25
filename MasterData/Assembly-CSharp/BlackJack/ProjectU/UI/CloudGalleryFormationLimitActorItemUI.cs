using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CloudGalleryFormationLimitActorItemUI : UIControllerBase
{
	public int m_charId;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bGImage;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./Lock", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_lock;

	[AutoBind("./Time", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_time;

	[AutoBind("./Time/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textOrange;

	[AutoBind("./Time/Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textRed;

	[AutoBind("./Up", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_up;

	public void RefreshUI(int p1)
	{
		m_charId = p1;
		UIUtility.SetSmallHeadIcon(m_heroImage, m_bGImage, p1);
		int num = CloudGalleryHelper.ActorLeftUseCount(p1);
		if (num == 0)
		{
			m_lock.SetActiveSafely(p2: true);
			m_time.SetActiveSafely(p2: false);
			m_up.SetActiveSafely(p2: false);
			return;
		}
		m_up.SetActiveSafely(CloudGalleryHelper.IsBonusActor(p1));
		m_lock.SetActiveSafely(p2: false);
		if (num > 2)
		{
			m_time.SetActiveSafely(p2: false);
		}
		else if (num == 2)
		{
			m_time.SetActiveSafely(p2: true);
			m_time.SetToUIStateExtra("Orange", p2: true);
			m_textOrange.text = 2.ToString();
		}
		else
		{
			m_time.SetActiveSafely(p2: true);
			m_time.SetToUIStateExtra("Red", p2: true);
			m_textRed.text = 1.ToString();
		}
	}
}
