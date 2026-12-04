using CSnap.UIFramework;
using Entitas;

namespace CSnap.Client;

public class BuildDeckSpecialSetParam : IParameterData, IResetable
{
	public int BDId;

	public uint RoleEntityId;

	public uint DropEntityId;

	public void Reset()
	{
		BDId = 0;
		RoleEntityId = 0u;
		DropEntityId = 0u;
	}
}
