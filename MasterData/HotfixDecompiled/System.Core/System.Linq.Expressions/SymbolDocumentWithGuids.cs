namespace System.Linq.Expressions
{
	internal sealed class SymbolDocumentWithGuids : SymbolDocumentInfo
	{
		[CompilerGenerated]
		private readonly Guid <Language>k__BackingField;

		[CompilerGenerated]
		private readonly Guid <LanguageVendor>k__BackingField;

		[CompilerGenerated]
		private readonly Guid <DocumentType>k__BackingField;

		internal SymbolDocumentWithGuids(string fileName, ref Guid language)
			: base(fileName)
		{
			<Language>k__BackingField = language;
			<DocumentType>k__BackingField = SymbolDocumentInfo.DocumentType_Text;
		}

		internal SymbolDocumentWithGuids(string fileName, ref Guid language, ref Guid vendor)
			: base(fileName)
		{
			<Language>k__BackingField = language;
			<LanguageVendor>k__BackingField = vendor;
			<DocumentType>k__BackingField = SymbolDocumentInfo.DocumentType_Text;
		}

		internal SymbolDocumentWithGuids(string fileName, ref Guid language, ref Guid vendor, ref Guid documentType)
			: base(fileName)
		{
			<Language>k__BackingField = language;
			<LanguageVendor>k__BackingField = vendor;
			<DocumentType>k__BackingField = documentType;
		}
	}
}
