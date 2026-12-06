using System;

namespace GameLogic.GameModules.MessageModule;

[Serializable]
public class ProtoData_Message_step
{
	public int id;

	public int option;

	public int index;

	public ProtoData_Message_step(int id, int option, int index)
	{
		this.id = id;
		this.option = option;
		this.index = index;
	}
}
