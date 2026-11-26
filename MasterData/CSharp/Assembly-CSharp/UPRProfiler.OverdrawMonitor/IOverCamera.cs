using UnityEngine;

namespace UPRProfiler.OverdrawMonitor;

public interface IOverCamera
{
	Camera targetCamera { get; set; }
}
