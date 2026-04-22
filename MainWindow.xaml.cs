using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Media3D;

< Window x: Class = "WpfGridLayouts.MainWindow"
xmlns = "http://schemas.microsoft.com/winfx/2006/xaml/presentation"
xmlns: x = "http://schemas.microsoft.com/winfx/2006/xaml"
        Title = "WPF Grid — 4 завдання"
        Height = "920"
        Width = "1480"
        WindowStartupLocation = "CenterScreen"
        Background = "#F0F0F0"<

    < Grid >
        < !--Основний Grid 2×2 для розділення вікна на 4 частини -->
        <Grid.RowDefinitions>
            <RowDefinition Height="*"/>
            <RowDefinition Height="*"/>
        </Grid.RowDefinitions>
        <Grid.ColumnDefinitions>
            <ColumnDefinition Width="*"/>
            <ColumnDefinition Width="*"/>
        </Grid.ColumnDefinitions>

        <!-- ====================== zadanie 1 ====================== -->
        <Border Grid.Row="0" Grid.Column="0" 
                Margin="12" 
                BorderBrush="#2C3E50" BorderThickness="3" 
                Background="White" CornerRadius="8">
            <Grid>
                <!-- Заголовок завдання -->
                <TextBlock Text="Завдання 1: Класичний CSS Grid" 
                           FontSize="18" FontWeight="Bold" 
                           HorizontalAlignment="Center" Margin="0,12,0,0"/>

                <!-- Внутрішній Grid для макету 1 -->
                <Grid Margin="20,60,20,20">
                    <Grid.RowDefinitions>
                        <RowDefinition Height="70"/>   <!-- Header -->
                        <RowDefinition Height="*"/>    <!-- Middle area -->
                        <RowDefinition Height="70"/>   <!-- Footer -->
                    </Grid.RowDefinitions>
                    <Grid.ColumnDefinitions>
                        <ColumnDefinition Width="160"/> <!-- Side Bar -->
                        <ColumnDefinition Width="*"/>   <!-- Content area -->
                    </Grid.ColumnDefinitions>

                    <!-- Header -->
                    <Border Grid.Row="0" Grid.ColumnSpan="2" 
                            Background="#4CAF50" BorderBrush="#263238" BorderThickness="4">
                        <TextBlock Text="Header" 
                                   HorizontalAlignment="Center" VerticalAlignment="Center"
                                   FontSize="28" FontWeight="SemiBold" Foreground="White"/>
                    </Border>

                    <!-- Side Bar -->
                    <Border Grid.Row="1" Grid.Column="0" 
                            Background="#4CAF50" BorderBrush="#263238" BorderThickness="4">
                        <TextBlock Text="Side Bar" 
                                   HorizontalAlignment="Center" VerticalAlignment="Center"
                                   FontSize="22" FontWeight="SemiBold" Foreground="White" TextWrapping="Wrap"/>
                    </Border>

                    <!-- Content area (вкладений Grid) -->
                    <Grid Grid.Row="1" Grid.Column="1">
                        <Grid.RowDefinitions>
                            <RowDefinition Height="2*"/>   <!-- Content 1 -->
                            <RowDefinition Height="*"/>    <!-- Content 2 + 3 -->
                        </Grid.RowDefinitions>
                        <Grid.ColumnDefinitions>
                            <ColumnDefinition Width="*"/>
                            <ColumnDefinition Width="*"/>
                        </Grid.ColumnDefinitions>

                        <!-- Content 1 -->
                        <Border Grid.Row="0" Grid.ColumnSpan="2" 
                                Background="#4CAF50" BorderBrush="#263238" BorderThickness="4">
                            <TextBlock Text="Content 1" 
                                       HorizontalAlignment="Center" VerticalAlignment="Center"
                                       FontSize="26" FontWeight="SemiBold" Foreground="White"/>
                        </Border>

                        <!-- Content 2 -->
                        <Border Grid.Row="1" Grid.Column="0" 
                                Background="#4CAF50" BorderBrush="#263238" BorderThickness="4">
                            <TextBlock Text="Content 2" 
                                       HorizontalAlignment="Center" VerticalAlignment="Center"
                                       FontSize="22" FontWeight="SemiBold" Foreground="White"/>
                        </Border>

                        <!-- Content 3 -->
                        <Border Grid.Row="1" Grid.Column="1" 
                                Background="#4CAF50" BorderBrush="#263238" BorderThickness="4">
                            <TextBlock Text="Content 3" 
                                       HorizontalAlignment="Center" VerticalAlignment="Center"
                                       FontSize="22" FontWeight="SemiBold" Foreground="White"/>
                        </Border>
                    </Grid>

                    <!-- Footer -->
                    <Border Grid.Row="2" Grid.ColumnSpan="2" 
                            Background="#4CAF50" BorderBrush="#263238" BorderThickness="4">
                        <TextBlock Text="Footer" 
                                   HorizontalAlignment="Center" VerticalAlignment="Center"
                                   FontSize="28" FontWeight="SemiBold" Foreground="White"/>
                    </Border>
                </Grid>
            </Grid>
        </Border>

        <!-- ====================== zadanka 2 ====================== -->
        <Border Grid.Row="0" Grid.Column="1" 
                Margin="12" 
                BorderBrush="#2C3E50" BorderThickness="3" 
                Background="White" CornerRadius="8">
            <Grid>
                <TextBlock Text="Завдання 2: Складний крос-макет" 
                           FontSize="18" FontWeight="Bold" 
                           HorizontalAlignment="Center" Margin="0,12,0,0"/>

                <Grid Margin="20,60,20,20">
                    <Grid.RowDefinitions>
                        <RowDefinition Height="90"/>   <!-- Top row -->
                        <RowDefinition Height="*"/>    <!-- Велика центральна область -->
                        <RowDefinition Height="110"/>  <!-- Lower Left / Right -->
                        <RowDefinition Height="80"/>   <!-- Bottom -->
                    </Grid.RowDefinitions>
                    <Grid.ColumnDefinitions>
                        <ColumnDefinition Width="1*"/>
                        <ColumnDefinition Width="1*"/>
                        <ColumnDefinition Width="1*"/>
                    </Grid.ColumnDefinitions>

                    <!-- Top Left -->
                    <Border Grid.Row="0" Grid.Column="0" Background="#4ECDC4" BorderBrush="#263238" BorderThickness="4">
                        <TextBlock Text="Top&#xA;Left" HorizontalAlignment="Center" VerticalAlignment="Center"
                                   FontSize="18" FontWeight="SemiBold" Foreground="White" TextAlignment="Center"/>
                    </Border>

                    <!-- Top Middle -->
                    <Border Grid.Row="0" Grid.Column="1" Background="#FF6B00" BorderBrush="#263238" BorderThickness="4">
                        <TextBlock Text="Top&#xA;Middle" HorizontalAlignment="Center" VerticalAlignment="Center"
                                   FontSize="18" FontWeight="SemiBold" Foreground="White" TextAlignment="Center"/>
                    </Border>

                    <!-- Top Right -->
                    <Border Grid.Row="0" Grid.Column="2" Background="#4ECDC4" BorderBrush="#263238" BorderThickness="4">
                        <TextBlock Text="Top&#xA;Right" HorizontalAlignment="Center" VerticalAlignment="Center"
                                   FontSize="18" FontWeight="SemiBold" Foreground="White" TextAlignment="Center"/>
                    </Border>

                    <!-- Центральна область (біла) з Center по центру -->
                    <Grid Grid.Row="1" Grid.ColumnSpan="3" Background="#FAFAFA">
                        <Border Width="200" Height="110" 
                                HorizontalAlignment="Center" VerticalAlignment="Center"
                                Background="#4ECDC4" BorderBrush="#263238" BorderThickness="4">
                            <TextBlock Text="Center" HorizontalAlignment="Center" VerticalAlignment="Center"
                                       FontSize="24" FontWeight="SemiBold" Foreground="White"/>
                        </Border>
                    </Grid>

                    <!-- Lower Left -->
                    <Border Grid.Row="2" Grid.Column="0" Background="#FF6B00" BorderBrush="#263238" BorderThickness="4" Margin="25,15,25,15">
                        <TextBlock Text="Left" HorizontalAlignment="Center" VerticalAlignment="Center"
                                   FontSize="20" FontWeight="SemiBold" Foreground="White"/>
                    </Border>

                    <!-- Lower Right -->
                    <Border Grid.Row="2" Grid.Column="2" Background="#FF6B00" BorderBrush="#263238" BorderThickness="4" Margin="25,15,25,15">
                        <TextBlock Text="Right" HorizontalAlignment="Center" VerticalAlignment="Center"
                                   FontSize="20" FontWeight="SemiBold" Foreground="White"/>
                    </Border>

                    <!-- Bottom of Screen -->
                    <Border Grid.Row="3" Grid.ColumnSpan="3" Background="#4ECDC4" BorderBrush="#263238" BorderThickness="4">
                        <TextBlock Text="Bottom of Screen" HorizontalAlignment="Center" VerticalAlignment="Center"
                                   FontSize="24" FontWeight="SemiBold" Foreground="White"/>
                    </Border>
                </Grid>
            </Grid>
        </Border>

        <!-- ====================== zadanka 3 ====================== -->
        <Border Grid.Row="1" Grid.Column="0" 
                Margin="12" 
                BorderBrush="#2C3E50" BorderThickness="3" 
                Background="White" CornerRadius="8">
            <Grid>
                <TextBlock Text="Завдання 3: Mondrian-стиль (нерегулярний Grid)" 
                           FontSize="18" FontWeight="Bold" 
                           HorizontalAlignment="Center" Margin="0,12,0,0"/>

                <!-- Mondrian Grid (багато рядків та стовпців + Span) -->
                <Grid Margin="20,60,20,20" Background="#E8F5E9">
                    <Grid.RowDefinitions>
                        <RowDefinition Height="0.6*"/>
                        <RowDefinition Height="2.2*"/>
                        <RowDefinition Height="0.9*"/>
                        <RowDefinition Height="1.8*"/>
                        <RowDefinition Height="1.2*"/>
                        <RowDefinition Height="0.7*"/>
                    </Grid.RowDefinitions>
                    <Grid.ColumnDefinitions>
                        <ColumnDefinition Width="0.9*"/>
                        <ColumnDefinition Width="2.1*"/>
                        <ColumnDefinition Width="1.4*"/>
                        <ColumnDefinition Width="0.6*"/>
                        <ColumnDefinition Width="1.7*"/>
                        <ColumnDefinition Width="1.1*"/>
                    </Grid.ColumnDefinitions>

                    <!-- Різні блоки з Span для імітації картини Мондріана -->
                    <!-- Лівий високий стовпець -->
                    <Border Grid.Row="0" Grid.RowSpan="6" Grid.Column="0" 
                            Background="#E8F5E9" BorderBrush="#1565C0" BorderThickness="5"/>

                    <!-- Верхній великий блок -->
                    <Border Grid.Row="0" Grid.Column="1" Grid.ColumnSpan="5" 
                            Background="#E8F5E9" BorderBrush="#1565C0" BorderThickness="5"/>

                    <!-- Великий центральний блок ліворуч -->
                    <Border Grid.Row="1" Grid.Column="1" Grid.RowSpan="2" Grid.ColumnSpan="2" 
                            Background="#E8F5E9" BorderBrush="#1565C0" BorderThickness="5"/>

                    <!-- Вертикальний блок посередині -->
                    <Border Grid.Row="1" Grid.Column="3" Grid.RowSpan="4" 
                            Background="#E8F5E9" BorderBrush="#1565C0" BorderThickness="5"/>

                    <!-- Праві верхні дрібні блоки -->
                    <Border Grid.Row="1" Grid.Column="4" Grid.ColumnSpan="2" 
                            Background="#E8F5E9" BorderBrush="#1565C0" BorderThickness="5"/>
                    <Border Grid.Row="2" Grid.Column="4" 
                            Background="#E8F5E9" BorderBrush="#1565C0" BorderThickness="5"/>
                    <Border Grid.Row="2" Grid.Column="5" 
                            Background="#E8F5E9" BorderBrush="#1565C0" BorderThickness="5"/>

                    <!-- Нижній великий блок -->
                    <Border Grid.Row="3" Grid.Column="1" Grid.ColumnSpan="2" 
                            Background="#E8F5E9" BorderBrush="#1565C0" BorderThickness="5"/>

                    <!-- Маленькі блоки праворуч знизу -->
                    <Border Grid.Row="3" Grid.Column="4" Grid.ColumnSpan="2" 
                            Background="#E8F5E9" BorderBrush="#1565C0" BorderThickness="5"/>
                    <Border Grid.Row="4" Grid.Column="1" 
                            Background="#E8F5E9" BorderBrush="#1565C0" BorderThickness="5"/>
                    <Border Grid.Row="4" Grid.Column="2" 
                            Background="#E8F5E9" BorderBrush="#1565C0" BorderThickness="5"/>
                    <Border Grid.Row="4" Grid.Column="4" 
                            Background="#E8F5E9" BorderBrush="#1565C0" BorderThickness="5"/>
                    <Border Grid.Row="4" Grid.Column="5" 
                            Background="#E8F5E9" BorderBrush="#1565C0" BorderThickness="5"/>

                    <!-- Нижній горизонтальний блок -->
                    <Border Grid.Row="5" Grid.Column="1" Grid.ColumnSpan="5" 
                            Background="#E8F5E9" BorderBrush="#1565C0" BorderThickness="5"/>

                    <!-- Додаткові маленькі блоки для точності -->
                    <Border Grid.Row="1" Grid.Column="4" Grid.RowSpan="1" 
                            Background="#E8F5E9" BorderBrush="#1565C0" BorderThickness="5"/>
                </Grid>
            </Grid>
        </Border>

        <!-- ====================== zadanka 4 ====================== -->
        <Border Grid.Row="1" Grid.Column="1" 
                Margin="12" 
                BorderBrush="#2C3E50" BorderThickness="3" 
                Background="White" CornerRadius="8">
            <Grid>
                <TextBlock Text="Завдання 4: Кнопки в Grid" 
                           FontSize="18" FontWeight="Bold" 
                           HorizontalAlignment="Center" Margin="0,12,0,0"/>

                <Grid Margin="20,60,20,20">
                    <Grid.RowDefinitions>
                        <RowDefinition Height="80"/>   <!-- Top Button -->
                        <RowDefinition Height="*"/>    <!-- Middle row -->
                        <RowDefinition Height="80"/>   <!-- Bottom Button -->
                    </Grid.RowDefinitions>
                    <Grid.ColumnDefinitions>
                        <ColumnDefinition Width="140"/> <!-- Left Button -->
                        <ColumnDefinition Width="*"/>   <!-- Center Button -->
                        <ColumnDefinition Width="140"/> <!-- Right Button -->
                    </Grid.ColumnDefinitions>

                    <!-- Top Button (широка) -->
                    <Button Grid.Row="0" Grid.ColumnSpan="3" 
                            Content="Button" 
                            FontSize="20" FontWeight="SemiBold"
                            Background="#EEEEEE" Foreground="#263238"
                            BorderBrush="#263238" BorderThickness="4" Margin="12"/>

                    <!-- Left Button (вертикальний) -->
                    <Button Grid.Row="1" Grid.Column="0" 
                            Content="Button" 
                            FontSize="20" FontWeight="SemiBold"
                            Background="#EEEEEE" Foreground="#263238"
                            BorderBrush="#263238" BorderThickness="4" Margin="12" VerticalAlignment="Stretch"/>

                    <!-- Center Button (великий) -->
                    <Button Grid.Row="1" Grid.Column="1" 
                            Content="Button" 
                            FontSize="26" FontWeight="SemiBold"
                            Background="#EEEEEE" Foreground="#263238"
                            BorderBrush="#263238" BorderThickness="4" Margin="12"/>

                    <!-- Right Button (вертикальний) -->
                    <Button Grid.Row="1" Grid.Column="2" 
                            Content="Button" 
                            FontSize="20" FontWeight="SemiBold"
                            Background="#EEEEEE" Foreground="#263238"
                            BorderBrush="#263238" BorderThickness="4" Margin="12" VerticalAlignment="Stretch"/>

                    <!-- Bottom Button (широка) -->
                    <Button Grid.Row="2" Grid.ColumnSpan="3" 
                            Content="Button" 
                            FontSize="20" FontWeight="SemiBold"
                            Background="#EEEEEE" Foreground="#263238"
                            BorderBrush="#263238" BorderThickness="4" Margin="12"/>
                </Grid>
            </Grid>
        </Border>

    </Grid>
</Window>