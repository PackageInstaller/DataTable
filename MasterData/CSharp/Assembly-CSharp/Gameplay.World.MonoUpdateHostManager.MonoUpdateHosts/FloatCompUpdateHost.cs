using Gameplay.Modules.BigWorld.Tools.ModelComponents;
using UnityEngine;

namespace Gameplay.World.MonoUpdateHostManager.MonoUpdateHosts;

public class FloatCompUpdateHost : MonoUpdateHostBase<FloatComponent, FloatCompUpdateDelegateData>
{
	public override void UpdateAll(float dt)
	{
		float time = Time.time;
		for (int i = 0; i < m_UpdateDatas.Count; i++)
		{
			FloatCompUpdateDelegateData floatCompUpdateDelegateData = m_UpdateDatas.get_Item(i);
			if ((bool)floatCompUpdateDelegateData.Transform)
			{
				Vector3 startPosition = floatCompUpdateDelegateData.StartPosition;
				float y = startPosition.y + Mathf.Sin(time * floatCompUpdateDelegateData.Speed) * floatCompUpdateDelegateData.Amplitude;
				floatCompUpdateDelegateData.Transform.position = new Vector3(startPosition.x, y, startPosition.z);
			}
		}
	}
}
