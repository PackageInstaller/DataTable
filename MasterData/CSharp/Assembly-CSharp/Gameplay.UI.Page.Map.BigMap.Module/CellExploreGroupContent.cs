using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class CellExploreGroupContent : UIModule
{
	private const string TOGGLE_MODULE_GROUP = "toggleModuleGroup";

	private const string TOGGLE_MODULE_NAME = "toggleModuleName";

	private LDynamicModuleBinderWrap<string> m_toggleModuleName;

	private LDynamicModule m_toggleModuleGroup;

	private const string ModuleBossAsset = "UI/Pages/Explore/Group/moduleExploreGroup_boss";

	private const string ModulePlayAsset = "UI/Pages/Explore/Group/moduleExploreGroup_play";

	private const string ModuleSightAsset = "UI/Pages/Explore/Group/moduleExploreGroup_sight";

	private ExploreGroupContentData m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_toggleModuleGroup = bind.Get<LDynamicModule>("toggleModuleGroup");
		m_toggleModuleName = new LDynamicModuleBinderWrap<string>("toggleModuleName", bind);
	}

	public override void Created()
	{
		RegisterToggleModules();
	}

	public void SetDataContent(ExploreGroupContentData data, int index = -1)
	{
		m_data = data;
		if (m_data == null || string.IsNullOrEmpty(m_data.module))
		{
			m_toggleModuleName.Value = string.Empty;
		}
		else
		{
			ApplyModuleContent();
		}
	}

	public void setDataContent(ExploreGroupContentData data, int index = -1)
	{
		SetDataContent(data, index);
	}

	private void RegisterToggleModules()
	{
		if (!(m_toggleModuleGroup == null))
		{
			m_toggleModuleGroup.AddToggleModuleDef("moduleExploreGroup_boss", "UI/Pages/Explore/Group/moduleExploreGroup_boss");
			m_toggleModuleGroup.AddToggleModuleDef("moduleExploreGroup_play", "UI/Pages/Explore/Group/moduleExploreGroup_play");
			m_toggleModuleGroup.AddToggleModuleDef("moduleExploreGroup_sight", "UI/Pages/Explore/Group/moduleExploreGroup_sight");
		}
	}

	private void ApplyModuleContent()
	{
		if (m_toggleModuleGroup == null || m_data == null)
		{
			return;
		}
		string module = m_data.module;
		if (!(module == "moduleExploreGroup_boss"))
		{
			if (module == "moduleExploreGroup_sight")
			{
				m_toggleModuleGroup.SetCurrentModuleByKey(this, m_data.module, ELPrefabLoadType.ForceSync, (ModuleExploreGroup_sight moduleExploreGroup_sight) =>
				{
					moduleExploreGroup_sight?.SetDataContent(m_data);
				});
			}
			else
			{
				m_toggleModuleGroup.SetCurrentModuleByKey(this, m_data.module, ELPrefabLoadType.ForceSync, (ModuleExploreGroup_play moduleExploreGroup_play) =>
				{
					moduleExploreGroup_play?.SetDataContent(m_data);
				});
			}
		}
		else
		{
			m_toggleModuleGroup.SetCurrentModuleByKey(this, m_data.module, ELPrefabLoadType.ForceSync, (ModuleExploreGroup_boss moduleExploreGroup_boss) =>
			{
				moduleExploreGroup_boss?.SetDataContent(m_data);
			});
		}
	}
}
