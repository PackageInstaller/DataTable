namespace Game.Base.UniScript.CanvasCore
{
	[Serializable]
	[ScriptHandler]
	public abstract class AScriptHandler
	{
		public abstract ETTask<bool> OnEnter(Entity scriptContext, AScriptBase scriptBase, ETCancellationToken cancellationToken = null);

		public virtual void OnExit(Entity scriptContext, AScriptBase scriptBase)
		{
		}
	}
}
