namespace VGame.Battle.Model.UniScript.Extensions
{
	public static class NodeExtension
	{
		public static Scene Domain(this Node self)
		{
			return ((Entity)(((Node)(self)).GraphAgent<Entity>())).DomainScene();
		}

		public static Scene ClientScene(this Node self)
		{
			return ((Entity)(((Node)(self)).GraphAgent<Entity>())).ClientScene();
		}
	}
}
