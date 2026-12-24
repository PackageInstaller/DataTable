namespace cfg
{
	public interface ICharacterExportData : IExcelExportData
	{
		string IExcelExportData.OwnerName => (((IExcelExportData)(this)).OwnerId).CharacterEditorKey();
	}
}
