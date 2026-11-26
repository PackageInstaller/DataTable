using System;
using System.Collections.Generic;

namespace P4;

public interface IP4StateProvider
{
	void WarmUp(IEnumerable<string> localPaths);

	Dictionary<string, string> GetStates(IEnumerable<string> localPaths, TimeSpan timeout);

	void Invalidate(IEnumerable<string> localPaths);

	void Clear();
}
