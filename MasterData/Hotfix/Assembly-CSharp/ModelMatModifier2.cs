using Framework.Helper;
using UnityEngine;

[CreateAssetMenu(menuName = "VR/Create Mat Modifier2")]
public class ModelMatModifier2 : ModelMatModifier
{
	public enum MM2Type
	{
		Add,
		Remove,
		Replace,
		PlayerReplaceAll
	}

	public static readonly string NAME_DEFAULT_MAT = "dft";

	public MM2Type Operation;

	public bool Restore;

	public WorldTrigger.Param Param;

	private bool _legal;

	public new void OnAfterDeserialize()
	{
	}

	public new void OnBeforeSerialize()
	{
	}

	protected override void Init()
	{
		_legal = legalCheck();
		if (_legal)
		{
			if (Operation == MM2Type.Add)
			{
				string in_nodeName = Param.GetString(0);
				string in_matName = Param.GetString(1);
				bool in_useDefaultMat = Param.GetInt(0) == 1;
				_model.AddMaterialToModel(in_useDefaultMat, in_matName, in_nodeName);
			}
			else if (Operation == MM2Type.Remove)
			{
				string in_nodeName2 = Param.GetString(0);
				string in_matName2 = Param.GetString(1);
				bool in_useDefaultMat2 = Param.GetInt(0) == 1;
				_model.RemoveMaterialToModel(in_useDefaultMat2, in_matName2, in_nodeName2);
			}
			else if (Operation == MM2Type.Replace)
			{
				string in_nodeName3 = Param.GetString(0);
				string in_matName3 = Param.GetString(1);
				bool in_useDefaultMat3 = Param.GetInt(0) == 1;
				string in_matName4 = Param.GetString(2);
				bool in_useDefaultMat4 = Param.GetInt(1) == 1;
				_model.RemoveMaterialToModel(in_useDefaultMat3, in_matName3, in_nodeName3);
				_model.AddMaterialToModel(in_useDefaultMat4, in_matName4, in_nodeName3);
			}
			else if (Operation == MM2Type.PlayerReplaceAll)
			{
				string in_matName5 = Param.GetString(0);
				_model.ReplayerAllMaterialToModel(in_matName5, in_restore: false);
			}
		}
	}

	protected override void Run()
	{
	}

	protected override void Term()
	{
		if (_legal && Restore)
		{
			if (Operation == MM2Type.Add)
			{
				string in_nodeName = Param.GetString(0);
				string in_matName = Param.GetString(1);
				bool in_useDefaultMat = Param.GetInt(0) == 1;
				_model.RemoveMaterialToModel(in_useDefaultMat, in_matName, in_nodeName);
			}
			else if (Operation == MM2Type.Remove)
			{
				string in_nodeName2 = Param.GetString(0);
				string in_matName2 = Param.GetString(1);
				bool in_useDefaultMat2 = Param.GetInt(0) == 1;
				_model.AddMaterialToModel(in_useDefaultMat2, in_matName2, in_nodeName2);
			}
			else if (Operation == MM2Type.Replace)
			{
				string in_nodeName3 = Param.GetString(0);
				string in_matName3 = Param.GetString(1);
				bool in_useDefaultMat3 = Param.GetInt(0) == 1;
				string in_matName4 = Param.GetString(2);
				bool in_useDefaultMat4 = Param.GetInt(1) == 1;
				_model.RemoveMaterialToModel(in_useDefaultMat4, in_matName4, in_nodeName3);
				_model.AddMaterialToModel(in_useDefaultMat3, in_matName3, in_nodeName3);
			}
			else if (Operation == MM2Type.PlayerReplaceAll)
			{
				string in_matName5 = Param.GetString(0);
				_model.ReplayerAllMaterialToModel(in_matName5, in_restore: true);
			}
		}
	}

	private bool legalCheck()
	{
		if (_model == null)
		{
			return false;
		}
		if (Operation == MM2Type.Replace)
		{
			string text = ((Param.GetInt(0) == 1) ? NAME_DEFAULT_MAT : Param.GetString(1));
			string text2 = ((Param.GetInt(1) == 1) ? NAME_DEFAULT_MAT : Param.GetString(2));
			if (text == text2)
			{
				return false;
			}
		}
		else if (Operation == MM2Type.PlayerReplaceAll)
		{
			if (Param.GetString(0).IsNullOrEmpty())
			{
				return false;
			}
		}
		else if (((Param.GetInt(0) == 1) ? NAME_DEFAULT_MAT : Param.GetString(1)).IsNullOrEmpty())
		{
			return false;
		}
		return true;
	}
}
