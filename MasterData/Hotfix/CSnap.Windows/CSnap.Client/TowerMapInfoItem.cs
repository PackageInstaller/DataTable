using System.Collections;
using Model;
using cfg.common;

namespace CSnap.Client;

public class TowerMapInfoItem : AUILoopCell
{
	private MonoTowerMapInfoItem monoData;

	private ModelTower _modelTower;

	private MonoEnemyHeadItem _monoEnemyData;

	public override void OnInitCell()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoTowerMapInfoItem>();
		}
		if (_modelTower == null)
		{
			_modelTower = ModelFacade4Lobby.GetModel<ModelTower>();
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (index >= 0 && index < dataList.Count)
		{
			int key = (int)dataList.get_Item(index);
			SceneGameModeConfig sceneGameModeConfig = PbConfigManager.GetTables().TbGameModesConfig.Get(key);
			if (sceneGameModeConfig != null)
			{
				monoData.txtMapName.SetTBText(sceneGameModeConfig.SceneName);
				monoData.txtMapDesc.SetTBText(sceneGameModeConfig.SceneDescription);
				UIUtils.SetImageAsync(sceneGameModeConfig.SceneIcon, monoData.imgMap);
			}
		}
	}
}
