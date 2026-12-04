using System.Collections.Generic;
using Entitas;

namespace CSnap.Client;

public interface IUTCAModelProcess<T> : IUTCAModelProcessBase, IResetable
{
	T Param { get; set; }

	List<IUTCAMonoOperator<T>> monoOperators { get; set; }
}
