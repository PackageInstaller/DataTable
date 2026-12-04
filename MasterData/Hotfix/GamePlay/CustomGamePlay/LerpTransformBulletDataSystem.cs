#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class LerpTransformBulletDataSystem : MonoUpdateSystemBase<Game>, IPreExecuteSystem, ISystem
{
	private float _lerpTime;

	public LerpTransformBulletDataSystem(IMatcher matcher)
		: base((IMatcher)Matcher.AllOf(ComponentIndex<Game, BulletTransformLerpComponent>.value))
	{
	}

	public LerpTransformBulletDataSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, BulletTransformLerpComponent>.value);
	}

	public void PreExecute()
	{
		_lerpTime = (GetWorld().CurrentFrameCommandFrameInterval + _lerpTime) / 2f;
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		GetWorld();
		Entity[] array = entities;
		foreach (Entity obj in array)
		{
			BulletDataComponent component = obj.GetComponent<BulletDataComponent, Game>();
			BulletTransformLerpComponent component2 = obj.GetComponent<BulletTransformLerpComponent, Game>();
			if (component != null && component2 != null)
			{
				component2.LastLogicPosition = component.LastPosition;
				component2.CurrentLogicPosition = component.Position;
				component2.ElapsedTime = 0f;
			}
			else
			{
				Log.Error("[Bullet]无法进行位移插值，请检查Component存在性");
			}
		}
	}

	public override void MonoUpdate(float deltaTime)
	{
		MonoLerpPosition(deltaTime);
	}

	private void MonoLerpPosition(float deltaTime)
	{
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		GetWorld();
		Entity[] array = entities;
		for (int i = 0; i < array.Length; i++)
		{
			BulletTransformLerpComponent component = array[i].GetComponent<BulletTransformLerpComponent, Game>();
			component.ElapsedTime += deltaTime;
			float s = component.ElapsedTime / _lerpTime;
			float3 currentPosition = math.lerp(component.LastLogicPosition, component.CurrentLogicPosition, s);
			component.CurrentPosition = currentPosition;
		}
	}
}
