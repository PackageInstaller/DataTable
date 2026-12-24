namespace Game.Base.UniScript.CanvasCore
{
	public abstract class AUpdateScriptHandler : AScriptHandler
	{
		public virtual bool Update(AScriptBase scriptContext)
		{
			return (byte)(1) != 0;
		}
	}
}
