namespace VGame.YIUI.ReflectionCardInherit
{
	public interface IReflectionInheritCardView
	{
		string EntryID { get; }

		void Render(ReflectionInheritEntryData entry, ReflectionInheritCardTag tag, ReflectionInheritController controller, UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect scroll);

		void SetDragPresentation(bool dragging);

		void SetInputEnabled(bool enabled);

		void Release();
	}
}
