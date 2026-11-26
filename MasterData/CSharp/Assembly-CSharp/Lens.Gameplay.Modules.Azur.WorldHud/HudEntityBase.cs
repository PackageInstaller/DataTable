using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class HudEntityBase : IClass
{
	public HudDataHandler DataHandler { get; private set; }

	public HudViewHandler ViewHandler { get; private set; }

	public WorldHudDefine.EWorldHudType HudType { get; private set; }

	public int Uuid
	{
		get
		{
			if (DataHandler == null)
			{
				return -1;
			}
			return DataHandler.Uuid;
		}
	}

	uint IClass.objIndex { get; set; }

	int IClass.version { get; set; }

	public virtual void OnReset()
	{
		ClassManager.Free(ViewHandler);
		ViewHandler = null;
		ClassManager.Free(DataHandler);
		DataHandler = null;
	}

	public virtual void Init(int uuid, WorldHudDefine.EWorldHudType hudType, WorldHudDefine.IUserTokenData userToken = null)
	{
		HudType = hudType;
		if (!WorldHudDefine.HudDataType.TryGetValue(hudType, out var value))
		{
			value = typeof(HudDataHandler);
		}
		if (!WorldHudDefine.HudViewType.TryGetValue(hudType, out var value2))
		{
			value2 = typeof(HudViewHandler);
		}
		DataHandler = ClassManager.Get(value) as HudDataHandler;
		ViewHandler = ClassManager.Get(value2) as HudViewHandler;
		DataHandler.Init(uuid, hudType, userToken);
		ViewHandler.Init(DataHandler);
	}

	public void Update(float dtime)
	{
		ViewHandler.Update(dtime);
	}

	public void Fresh()
	{
		DataHandler.CollectHudInfo();
		if (ViewHandler.Gameobject != null)
		{
			ViewHandler.RefreshView();
		}
	}
}
