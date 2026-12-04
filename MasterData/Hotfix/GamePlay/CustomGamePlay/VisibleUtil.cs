#define LOG_WARNING
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class VisibleUtil
{
	public static bool IsInCamera(World world, Entity targetEntity)
	{
		if (targetEntity == null)
		{
			return false;
		}
		VisibleInfoComponent visibleInfoComponent = targetEntity.GetComponent<VisibleInfoComponent, Game>();
		if (visibleInfoComponent == null)
		{
			visibleInfoComponent = targetEntity.AddComponent<VisibleInfoComponent, Game>(1);
		}
		if (world.CommandFrame == visibleInfoComponent.CommandFrame)
		{
			return visibleInfoComponent.Visible;
		}
		if (targetEntity.GetEntityActor<IEntityActor>() is IVisibleProxy visibleProxy)
		{
			visibleInfoComponent.CommandFrame = world.CommandFrame;
			visibleInfoComponent.Visible = visibleProxy.IsRenderedVisible();
			return visibleInfoComponent.Visible;
		}
		Log.Warning($"[rose] targetEntity:{targetEntity.ID} do not Inheritance  IVisibleProxy");
		return true;
	}
}
