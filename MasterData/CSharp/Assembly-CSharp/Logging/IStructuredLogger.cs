using System;
using System.Collections.Generic;

namespace Logging;

public interface IStructuredLogger
{
	void Log(LogLvl lvl, string evt, string msg = null, string batchId = null, string key = null, long? elapsedMs = null, Dictionary<string, object> extras = null, Exception ex = null);
}
