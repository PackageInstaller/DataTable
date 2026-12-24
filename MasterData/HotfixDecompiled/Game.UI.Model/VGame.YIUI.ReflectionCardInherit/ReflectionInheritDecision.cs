namespace VGame.YIUI.ReflectionCardInherit
{
	public sealed class ReflectionInheritDecision
	{
		public ReflectionInheritError Error;

		public ReflectionInheritOperation Operation;

		public int TargetSlotIndex = -1;

		public bool Success => Error == (ReflectionInheritError)(0);
	}
}
