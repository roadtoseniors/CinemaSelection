using System;
using System.Collections.Generic;

namespace CinemaSelection.Entities;

public partial class Hall
{
    public int Id { get; set; }

    public string? SerialHalls { get; set; }

    public string? SerialNumber { get; set; }

    public int? Name { get; set; }

    public int? CinemaName { get; set; }

    public string? CinemaAddress { get; set; }

    public int? UserId { get; set; }

    public int? Capacity { get; set; }

    public int? HallType { get; set; }

    public int? ScreenType { get; set; }

    public string? ScreenSize { get; set; }

    public int? SoundSystem { get; set; }

    public int? Status { get; set; }

    public string? Manager { get; set; }

    public string? Technician { get; set; }

    public string? InstallDate { get; set; }

    public string? LastMaintenanceDate { get; set; }

    public string? Notes { get; set; }

    public int? WorkingHours { get; set; }

    public string? Coordinates { get; set; }

    public int? RowCount { get; set; }

    public int? SeatsPerRow { get; set; }

    public int? HasWheelchairAccess { get; set; }

    public int? AirConditioning { get; set; }

    public string? Timezone { get; set; }

    public virtual AirConditioning? AirConditioningNavigation { get; set; }

    public virtual CinemaName? CinemaNameNavigation { get; set; }

    public virtual HallType? HallTypeNavigation { get; set; }

    public virtual Name? NameNavigation { get; set; }

    public virtual ScreenType? ScreenTypeNavigation { get; set; }

    public virtual SoundSystem? SoundSystemNavigation { get; set; }

    public virtual Status? StatusNavigation { get; set; }

    public virtual SerialUser? User { get; set; }

    public virtual WorkingHouse? WorkingHoursNavigation { get; set; }
}
