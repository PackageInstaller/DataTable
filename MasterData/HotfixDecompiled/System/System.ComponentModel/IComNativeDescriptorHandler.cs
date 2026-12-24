namespace System.ComponentModel
{
	[Obsolete("This interface has been deprecated. Add a TypeDescriptionProvider to handle type TypeDescriptor.ComObjectType instead.  https://go.microsoft.com/fwlink/?linkid=14202")]
	public interface IComNativeDescriptorHandler
	{
		AttributeCollection GetAttributes(object component);

		string GetClassName(object component);

		TypeConverter GetConverter(object component);

		EventDescriptor GetDefaultEvent(object component);

		PropertyDescriptor GetDefaultProperty(object component);

		object GetEditor(object component, Type baseEditorType);

		EventDescriptorCollection GetEvents(object component);

		EventDescriptorCollection GetEvents(object component, Attribute[] attributes);

		PropertyDescriptorCollection GetProperties(object component, Attribute[] attributes);
	}
}
