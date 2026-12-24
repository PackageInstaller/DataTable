namespace FrameSync.Utils
{
	internal static class ThrowHelper
	{
		[MethodImpl((MethodImplOptions)8)]
		internal static void ThrowArgumentOutOfRangeException()
		{
			ThrowArgumentOutOfRangeException(ExceptionArgument.index, ExceptionResource.ArgumentOutOfRange_Index);
		}

		internal static void ThrowWrongKeyTypeArgumentException(object key, Type targetType)
		{
			throw new ArgumentException("WrongKeyTypeArgumentException");
		}

		internal static void ThrowWrongValueTypeArgumentException(object value, Type targetType)
		{
			throw new ArgumentException("WrongValueTypeArgumentException");
		}

		internal static void ThrowKeyNotFoundException()
		{
			throw new KeyNotFoundException();
		}

		internal static void ThrowArgumentException(ExceptionResource resource)
		{
			throw new ArgumentException("ArgumentException:" + GetResourceName(resource));
		}

		internal static void ThrowArgumentException(ExceptionResource resource, ExceptionArgument argument)
		{
			throw new ArgumentException("ArgumentException:" + GetResourceName(resource), GetArgumentName(argument));
		}

		internal static void ThrowArgumentNullException(ExceptionArgument argument)
		{
			throw new ArgumentNullException(GetArgumentName(argument));
		}

		internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument)
		{
			throw new ArgumentOutOfRangeException(GetArgumentName(argument));
		}

		internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument, ExceptionResource resource)
		{
			throw new ArgumentOutOfRangeException(GetArgumentName(argument), GetResourceName(resource));
		}

		internal static void ThrowInvalidOperationException(ExceptionResource resource)
		{
			throw new InvalidOperationException(GetResourceName(resource));
		}

		internal static void ThrowSerializationException(ExceptionResource resource)
		{
			throw new SerializationException(GetResourceName(resource));
		}

		internal static void ThrowSecurityException(ExceptionResource resource)
		{
			throw new SecurityException(GetResourceName(resource));
		}

		internal static void ThrowNotSupportedException(ExceptionResource resource)
		{
			throw new NotSupportedException(GetResourceName(resource));
		}

		internal static void ThrowUnauthorizedAccessException(ExceptionResource resource)
		{
			throw new UnauthorizedAccessException(GetResourceName(resource));
		}

		internal static void ThrowObjectDisposedException(string objectName, ExceptionResource resource)
		{
			throw new ObjectDisposedException(objectName, GetResourceName(resource));
		}

		internal static string GetArgumentName(ExceptionArgument argument)
		{
			return argument switch
			{
				ExceptionArgument.obj => "obj", 
				ExceptionArgument.dictionary => "dictionary", 
				ExceptionArgument.dictionaryCreationThreshold => "dictionaryCreationThreshold", 
				ExceptionArgument.array => "array", 
				ExceptionArgument.info => "info", 
				ExceptionArgument.key => "key", 
				ExceptionArgument.collection => "collection", 
				ExceptionArgument.list => "list", 
				ExceptionArgument.match => "match", 
				ExceptionArgument.converter => "converter", 
				ExceptionArgument.queue => "queue", 
				ExceptionArgument.stack => "stack", 
				ExceptionArgument.capacity => "capacity", 
				ExceptionArgument.index => "index", 
				ExceptionArgument.startIndex => "startIndex", 
				ExceptionArgument.value => "value", 
				ExceptionArgument.count => "count", 
				ExceptionArgument.arrayIndex => "arrayIndex", 
				ExceptionArgument.name => "name", 
				ExceptionArgument.mode => "mode", 
				_ => string.Empty, 
			};
		}

		internal static string GetResourceName(ExceptionResource resource)
		{
			return resource switch
			{
				ExceptionResource.Argument_ImplementIComparable => "Argument_ImplementIComparable", 
				ExceptionResource.Argument_InvalidType => "Argument_InvalidType", 
				ExceptionResource.Argument_InvalidArgumentForComparison => "Argument_InvalidArgumentForComparison", 
				ExceptionResource.Argument_InvalidRegistryKeyPermissionCheck => "Argument_InvalidRegistryKeyPermissionCheck", 
				ExceptionResource.ArgumentOutOfRange_NeedNonNegNum => "ArgumentOutOfRange_NeedNonNegNum", 
				ExceptionResource.Arg_ArrayPlusOffTooSmall => "Arg_ArrayPlusOffTooSmall", 
				ExceptionResource.Arg_NonZeroLowerBound => "Arg_NonZeroLowerBound", 
				ExceptionResource.Arg_RankMultiDimNotSupported => "Arg_RankMultiDimNotSupported", 
				ExceptionResource.Arg_RegKeyDelHive => "Arg_RegKeyDelHive", 
				ExceptionResource.Arg_RegKeyStrLenBug => "Arg_RegKeyStrLenBug", 
				ExceptionResource.Arg_RegSetStrArrNull => "Arg_RegSetStrArrNull", 
				ExceptionResource.Arg_RegSetMismatchedKind => "Arg_RegSetMismatchedKind", 
				ExceptionResource.Arg_RegSubKeyAbsent => "Arg_RegSubKeyAbsent", 
				ExceptionResource.Arg_RegSubKeyValueAbsent => "Arg_RegSubKeyValueAbsent", 
				ExceptionResource.Argument_AddingDuplicate => "Argument_AddingDuplicate", 
				ExceptionResource.Serialization_InvalidOnDeser => "Serialization_InvalidOnDeser", 
				ExceptionResource.Serialization_MissingKeyValuePairs => "Serialization_MissingKeyValuePairs", 
				ExceptionResource.Serialization_NullKey => "Serialization_NullKey", 
				ExceptionResource.Argument_InvalidArrayType => "Argument_InvalidArrayType", 
				ExceptionResource.NotSupported_KeyCollectionSet => "NotSupported_KeyCollectionSet", 
				ExceptionResource.NotSupported_ValueCollectionSet => "NotSupported_ValueCollectionSet", 
				ExceptionResource.ArgumentOutOfRange_SmallCapacity => "ArgumentOutOfRange_SmallCapacity", 
				ExceptionResource.ArgumentOutOfRange_Index => "ArgumentOutOfRange_Index", 
				ExceptionResource.Argument_InvalidOffLen => "Argument_InvalidOffLen", 
				ExceptionResource.Argument_ItemNotExist => "Argument_ItemNotExist", 
				ExceptionResource.ArgumentOutOfRange_Count => "ArgumentOutOfRange_Count", 
				ExceptionResource.ArgumentOutOfRange_InvalidThreshold => "ArgumentOutOfRange_InvalidThreshold", 
				ExceptionResource.ArgumentOutOfRange_ListInsert => "ArgumentOutOfRange_ListInsert", 
				ExceptionResource.NotSupported_ReadOnlyCollection => "NotSupported_ReadOnlyCollection", 
				ExceptionResource.InvalidOperation_CannotRemoveFromStackOrQueue => "InvalidOperation_CannotRemoveFromStackOrQueue", 
				ExceptionResource.InvalidOperation_EmptyQueue => "InvalidOperation_EmptyQueue", 
				ExceptionResource.InvalidOperation_EnumOpCantHappen => "InvalidOperation_EnumOpCantHappen", 
				ExceptionResource.InvalidOperation_EnumFailedVersion => "InvalidOperation_EnumFailedVersion", 
				ExceptionResource.InvalidOperation_EmptyStack => "InvalidOperation_EmptyStack", 
				ExceptionResource.ArgumentOutOfRange_BiggerThanCollection => "ArgumentOutOfRange_BiggerThanCollection", 
				ExceptionResource.InvalidOperation_EnumNotStarted => "InvalidOperation_EnumNotStarted", 
				ExceptionResource.InvalidOperation_EnumEnded => "InvalidOperation_EnumEnded", 
				ExceptionResource.NotSupported_SortedListNestedWrite => "NotSupported_SortedListNestedWrite", 
				ExceptionResource.InvalidOperation_NoValue => "InvalidOperation_NoValue", 
				ExceptionResource.InvalidOperation_RegRemoveSubKey => "InvalidOperation_RegRemoveSubKey", 
				ExceptionResource.Security_RegistryPermission => "Security_RegistryPermission", 
				ExceptionResource.UnauthorizedAccess_RegistryNoWrite => "UnauthorizedAccess_RegistryNoWrite", 
				ExceptionResource.ObjectDisposed_RegKeyClosed => "ObjectDisposed_RegKeyClosed", 
				ExceptionResource.NotSupported_InComparableType => "NotSupported_InComparableType", 
				_ => string.Empty, 
			};
		}
	}
}
