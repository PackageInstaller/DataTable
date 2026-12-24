namespace VGame.ModelView
{
	[DocumentationSorting(DocumentationSortingAttribute.Level.UserRef)]
	[AddComponentMenu("")]
	[SaveDuringPlay]
	public class CinemachineTransposerCustom : CinemachineTransposer
	{
		public Vector2 m_YAdjustMin;

		public Vector2 m_YAdjustMax;
	}
}
