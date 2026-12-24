namespace VGame.ModelView.Profile.PlatformPerformance
{
	public struct GradeChoice
	{
		public EGMGrade grade;

		public string showName;

		public string cnName;

		public bool metaResolved;

		public static GradeChoice Empty(EGMGrade grade)
		{
			string text = grade.ToString();
			return new GradeChoice
			{
				grade = grade,
				showName = text,
				cnName = CustomSettingMetaConfig.GetDefaultGradeCnName((EGMGrade)((int)grade)),
				metaResolved = ((byte)(0) != 0)
			};
		}
	}
}
