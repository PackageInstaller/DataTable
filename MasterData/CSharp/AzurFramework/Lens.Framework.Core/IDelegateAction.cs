using System;

namespace Lens.Framework.Core;

internal interface IDelegateAction
{
	Action Action { get; }

	string Remark { get; }

	bool IsValid();
}
