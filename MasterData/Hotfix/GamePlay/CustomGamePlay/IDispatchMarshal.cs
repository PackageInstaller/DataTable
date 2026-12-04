using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public interface IDispatchMarshal : IResetable
{
	void InitMarshal(World world, AIDispatchSingletonComponent inData);

	void DispatchRoleAndFireAuth(List<IDispatchRole> dispatchRoles);
}
