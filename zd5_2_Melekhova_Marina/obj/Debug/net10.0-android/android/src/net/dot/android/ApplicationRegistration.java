package net.dot.android;

public class ApplicationRegistration {

	public static android.content.Context Context;

	public static void registerApplications ()
	{
		// Application and Instrumentation ACWs must be registered first.
		mono.android.Runtime.register ("zd4_Melekhova_Marina.MainApplication, zd5_1_Melekhova_Marina, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", crc643f9e46cb42c630b3.MainApplication.class, crc643f9e46cb42c630b3.MainApplication.__md_methods);
		mono.android.Runtime.register ("Microsoft.Maui.MauiApplication, Microsoft.Maui, Version=10.0.0.0, Culture=neutral, PublicKeyToken=null", crc6488302ad6e9e4df1a.MauiApplication.class, crc6488302ad6e9e4df1a.MauiApplication.__md_methods);
		
	}
}
