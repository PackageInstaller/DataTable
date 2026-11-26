namespace Azur.Gameplay.Task;

public class TaskWorldUnitStateChange : TaskEntityBase
{
	public int sceneId;

	public int worldMapId;

	public WorldMapObjType worldMapObjType;

	public WorldMapObjStateType worldMapObjStateType;

	public override void Execute()
	{
		base.Execute();
		base.RegisterLinstener(TriggerOver);
	}

	public override void Creat()
	{
		InitTaskActionData();
		base.Creat();
	}

	public void TriggerOver()
	{
		HandleWorldMapObjState();
		StepOver();
		Complate();
	}

	private void HandleWorldMapObjState()
	{
	}

	private void InitTaskActionData()
	{
		TaskWorldUnitStaetChangeData contentData = GetContentData<TaskWorldUnitStaetChangeData>();
		if (contentData != null)
		{
			sceneId = contentData.sceneId;
			worldMapId = contentData.worldMapId;
			worldMapObjType = (WorldMapObjType)contentData.worldMapObjType;
			worldMapObjStateType = (WorldMapObjStateType)contentData.worldMapObjStateType;
		}
	}
}
