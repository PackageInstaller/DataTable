using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class ModelAvatar
{
	private Transform _root;

	private ModelType _modelType;

	private GameData_ModelAvatar _data;

	private Buddy _bindBuddy;

	private Character _bindChar;

	private GameData_Model _modelData;

	private CommonModel _model;

	public GameData_ModelAvatar Data => _data;

	public GameData_Model ModelData => _modelData;

	public CommonModel Model => _model;

	public bool ModelActivated
	{
		get
		{
			if (_model != null)
			{
				return _model.gameObject.activeSelf;
			}
			return false;
		}
	}

	public ModelAvatar(int modelId)
	{
		_modelData = Singleton<DataHub>.Get().GetData<GameData_Model>(modelId);
	}

	public ModelAvatar(Character character)
	{
		_bindChar = character;
		if (_bindChar.Data.model != 0)
		{
			_modelData = Singleton<DataHub>.Get().GetData<GameData_Model>(_bindChar.Data.model);
		}
	}

	public ModelAvatar(Buddy buddy)
	{
		_bindBuddy = buddy;
		_bindChar = buddy?.BindChar;
	}

	public void Init(Transform root, ModelType type)
	{
		_root = root;
		_modelType = type;
	}

	public void ActivateModel(bool value)
	{
		if (_model != null)
		{
			_model.gameObject.SetActive(value);
			if (value)
			{
				_model.PlayDefault(queued: false, 0f);
			}
		}
	}

	public void CreateModel()
	{
		if (_model != null)
		{
			DestroyModel();
		}
		if (!string.IsNullOrEmpty(_modelData?.resPath))
		{
			_model = MonoSingleton<ModelMgr>.Get().GetModel(_modelData.resPath, _modelType, playStage: false);
			if (_model != null)
			{
				Misc.SetParent(_model.CachedTrans, _root, keepLayer: true, resetScale: false);
			}
		}
	}

	public void DestroyModel()
	{
		if (_model != null)
		{
			if (_model.CachedTrans.parent == _root)
			{
				MonoSingleton<ModelMgr>.Get()?.Terminate(_model);
			}
			_model = null;
		}
	}

	public void SetAvatarID(int id)
	{
		GameData_ModelAvatar gameData_ModelAvatar = null;
		if (id == 0)
		{
			new List<int>();
			if (_bindChar != null)
			{
				Singleton<DataHub>.Get().GetDataList(out List<GameData_ModelAvatar> dataList);
				for (int i = 0; i < dataList.Count; i++)
				{
					if (dataList.get_Item(i).charId == _bindChar.Data.ID)
					{
						gameData_ModelAvatar = dataList.get_Item(i);
						break;
					}
				}
			}
			else if (_bindBuddy != null && _bindBuddy.OwnerPlayer != null)
			{
				Singleton<DataHub>.Get().GetDataList(out List<GameData_ModelAvatar> dataList2);
				int disposition = _bindBuddy.OwnerPlayer.Disposition;
				for (int j = 0; j < dataList2.Count; j++)
				{
					if (dataList2.get_Item(j).charId == _bindBuddy.ID && (dataList2.get_Item(j).disposition & (1 << disposition)) != 0)
					{
						gameData_ModelAvatar = dataList2.get_Item(j);
						break;
					}
				}
			}
		}
		else
		{
			int num = 0;
			if (_data != null)
			{
				num = _data.ID;
			}
			if (num != id)
			{
				gameData_ModelAvatar = Singleton<DataHub>.Get().GetData<GameData_ModelAvatar>(id);
			}
		}
		if (gameData_ModelAvatar == null)
		{
			if (_bindChar != null)
			{
				Singleton<DataHub>.Get().GetDataList(out List<GameData_ModelAvatar> dataList3);
				for (int k = 0; k < dataList3.Count; k++)
				{
					if (dataList3.get_Item(k).defaultModel == 1 && dataList3.get_Item(k).charId == _bindChar.Data.ID)
					{
						gameData_ModelAvatar = dataList3.get_Item(k);
						break;
					}
				}
			}
			else if (_bindBuddy != null && _bindBuddy.OwnerPlayer != null)
			{
				Singleton<DataHub>.Get().GetDataList(out List<GameData_ModelAvatar> dataList4);
				int disposition2 = _bindBuddy.OwnerPlayer.Disposition;
				for (int l = 0; l < dataList4.Count; l++)
				{
					if (dataList4.get_Item(l).defaultModel == 1 && dataList4.get_Item(l).charId == _bindBuddy.ID && (dataList4.get_Item(l).disposition & (1 << disposition2)) != 0)
					{
						gameData_ModelAvatar = dataList4.get_Item(l);
						break;
					}
				}
			}
		}
		if (gameData_ModelAvatar == null)
		{
			return;
		}
		bool modelActivated = ModelActivated;
		Transform root = _root;
		Vector3 pos = Vector3.zero;
		Quaternion rot = Quaternion.identity;
		Character bindChar = _bindChar;
		int num2 = -1;
		if (bindChar == null && _bindBuddy != null)
		{
			bindChar = _bindBuddy.BindChar;
		}
		if (bindChar != null)
		{
			pos = bindChar.Position;
			rot = bindChar.Rotation;
			if (bindChar.ActiveModel != null)
			{
				num2 = bindChar.ActiveModel.gameObject.layer;
			}
		}
		DestroyModel();
		_data = gameData_ModelAvatar;
		_modelData = Singleton<DataHub>.Get().GetData<GameData_Model>(_data.modelId);
		if (_modelData != null && root != null)
		{
			Init(root, _modelType);
			CreateModel();
			bindChar?.SetLocation(pos, rot);
			if (!modelActivated)
			{
				ActivateModel(value: false);
			}
			else
			{
				_model.PlayDefault(queued: false, 0f);
			}
			if (num2 != -1)
			{
				_model.SetLayer(num2);
			}
		}
	}
}
