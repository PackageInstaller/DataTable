using System;
using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

public class cellStarContainer : UIModule
{
	protected const string DYNAMIC_STAR = "dynamic_star";

	protected LDynamicModuleBinderWrap<string> m_dynamicStar;

	private const string KeyNormalStar = "cellNormalStar";

	private const string KeySoulEssenceStar = "cellSoulEssenceStar";

	private const string PathNormalStar = "UI/CommonModules/Star/cellNormalStar";

	private const string PathSoulEssenceStar = "UI/CommonModules/Star/cellSoulessenceStar";

	private LDynamicModule m_starDynamicModule;

	public override void BindComponent()
	{
		base.BindComponent();
		m_dynamicStar = new LDynamicModuleBinderWrap<string>("dynamic_star", bind);
	}

	public override void Created()
	{
		m_starDynamicModule = bind.Get<LDynamicModule>("dynamic_star");
		m_starDynamicModule.AddToggleModuleDef("cellNormalStar", "UI/CommonModules/Star/cellNormalStar");
		m_starDynamicModule.AddToggleModuleDef("cellSoulEssenceStar", "UI/CommonModules/Star/cellSoulessenceStar");
	}

	public void Refresh(int type, bool bActive)
	{
		switch (type)
		{
		case 1:
			LoadNormalStar((cellNormalStar star) =>
			{
				star?.Refresh(bActive);
			});
			break;
		case 2:
			LoadSoulEssenceStar((cellSoulEssenceStar star) =>
			{
				star?.Refresh(bActive ? ESoulEseenceAnimType.Act : ESoulEseenceAnimType.Idle);
			});
			break;
		}
	}

	public void Refresh(int type, ESoulEseenceAnimType animType)
	{
		switch (type)
		{
		case 1:
			LoadNormalStar((cellNormalStar star) =>
			{
				star?.Refresh(bActive: true);
			});
			break;
		case 2:
			LoadSoulEssenceStar((cellSoulEssenceStar star) =>
			{
				star?.Refresh(animType);
			});
			break;
		}
	}

	public void RefreshSoulEssenceStar(ESoulEseenceAnimType type)
	{
		LoadSoulEssenceStar((cellSoulEssenceStar star) =>
		{
			star?.Refresh(type);
		});
	}

	private void LoadNormalStar(Action<cellNormalStar> onReady)
	{
		m_starDynamicModule.SetCurrentModuleByKey(this, "cellNormalStar", ELPrefabLoadType.ForceAsync, onReady);
	}

	private void LoadSoulEssenceStar(Action<cellSoulEssenceStar> onReady)
	{
		m_starDynamicModule.SetCurrentModuleByKey(this, "cellSoulEssenceStar", ELPrefabLoadType.ForceAsync, onReady);
	}
}
