using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class CharacterRankUIController : UIControllerBase
{
	private int m_lastCharId;

	private int m_lastSkinId;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticHeroWrap;

	public void ShowSpine(int p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int num = m_lastSkinId;
		if (projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			IStaticActor staticActor = projectUPlayerContext.GamePlayer._0024snD(p1);
			if (staticActor != null)
			{
				num = staticActor._0024JJC();
			}
		}
		if (num != m_lastSkinId)
		{
			m_heroWrap.SetActor(num, EFlatActorRootType.ActorSkin, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
			m_heroWrap.SetNormalColor();
		}
		m_lastCharId = p1;
		m_lastSkinId = num;
	}
}
