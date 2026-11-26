using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public interface ITimeline
{
	GameObject gameObject { get; set; }

	long index { get; set; }

	bool canBreak { get; set; }

	float duration { get; set; }

	bool autoFree { get; set; }

	float freeTime { get; set; }

	void Create();

	void Dispatch(ETimelineCycleType cycleType, ETimelineEventType type, object str);

	void AddEvent(ETimelineCycleType type, TimelineEventHandler handler);

	void RemoveEvent(ETimelineCycleType type, TimelineEventHandler handler);

	void Bind(Transform trans, ETimelineBindType bindType, Vector3 offset, Vector3 eulerOffset, bool canBreak, Dictionary<string, Object> genericBinding, TimelineHandler onTimelineOver);

	void ForceFree();

	void Pause();

	void Resume();

	void Stop();

	void Play();

	void Evaluate(float time);

	void Validate();

	void SetTime(float time);

	void SetUpdateMode(ETimelineUpdateMode mode);
}
